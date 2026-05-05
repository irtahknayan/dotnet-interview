namespace TodoApi.Repository;
using Microsoft.Data.Sqlite;


public class DatabaseInitializer
{
    private readonly SqliteConnection _connection;

    public DatabaseInitializer(SqliteConnection connection)
    {
        _connection = connection;
    }

    public void Initialize()
    {
        _connection.Open();

        var command = _connection.CreateCommand();
        command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Todos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    IsCompleted INTEGER NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL
                )
            ";

        command.ExecuteNonQuery();

        Console.WriteLine("Database initialized successfully");
    }
}


