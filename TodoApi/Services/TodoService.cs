using Microsoft.Data.Sqlite;
using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService : ITodoService
    {
        private readonly SqliteConnection _connection;

        public TodoService(SqliteConnection connection)
        {
            _connection = connection;
        }

        public Todo CreateTodo(Todo todo)
        {
            _connection.Open();

            var command = _connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Todos (Title, Description, IsCompleted, CreatedAt)
                VALUES (@title, @description, @isCompleted, @createdAt);
                SELECT last_insert_rowid();
            ";

            command.Parameters.AddWithValue("@title", todo.Title);
            command.Parameters.AddWithValue("@description", todo.Description ?? "");
            command.Parameters.AddWithValue("@isCompleted", todo.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@createdAt", DateTime.UtcNow.ToString("o"));

            var id = Convert.ToInt32(command.ExecuteScalar());

            todo.Id = id;
            todo.CreatedAt = DateTime.UtcNow;

            return todo;
        }

        public List<Todo> GetAllTodos()
        {
            _connection.Open();

            var todos = new List<Todo>();
            var command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM Todos";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                todos.Add(MapTodo(reader));
            }

            return todos;
        }

        public Todo? GetTodoById(int id)
        {
            _connection.Open();

            var command = _connection.CreateCommand();
            command.CommandText = "SELECT * FROM Todos WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (reader.Read())
                return MapTodo(reader);

            return null;
        }

        public Todo? UpdateTodo(int id, Todo todo)
        {
            _connection.Open();

            var command = _connection.CreateCommand();
            command.CommandText = @"
                UPDATE Todos
                SET Title = @title,
                    Description = @description,
                    IsCompleted = @isCompleted
                WHERE Id = @id
            ";

            command.Parameters.AddWithValue("@title", todo.Title);
            command.Parameters.AddWithValue("@description", todo.Description ?? "");
            command.Parameters.AddWithValue("@isCompleted", todo.IsCompleted ? 1 : 0);
            command.Parameters.AddWithValue("@id", id);

            var rows = command.ExecuteNonQuery();

            if (rows == 0)
                return null;

            todo.Id = id;
            return todo;
        }

        public bool DeleteTodo(int id)
        {
            _connection.Open();

            var command = _connection.CreateCommand();
            command.CommandText = "DELETE FROM Todos WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }

        private static Todo MapTodo(SqliteDataReader reader)
        {
            return new Todo
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                IsCompleted = reader.GetInt32(3) == 1,
                CreatedAt = DateTime.Parse(reader.GetString(4))
            };
        }
    }
}