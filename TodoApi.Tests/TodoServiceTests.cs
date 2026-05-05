using Xunit;
using Microsoft.Data.Sqlite;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Tests;

public class TodoServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var command = _connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE Todos (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Description TEXT,
                IsCompleted INTEGER NOT NULL,
                CreatedAt TEXT NOT NULL
            )";
        command.ExecuteNonQuery();


        _service = new TodoService(_connection);
    }

    [Fact]
    public void CreateTodo_ShouldReturnTodo_WithId()
    {
        // Arrange
        var todo = new Todo { Title = "Test" };

        // Act
        var result = _service.CreateTodo(todo);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
    }

    [Fact]
    public void GetAllTodos_ShouldReturnTodos()
    {
        // Arrange
        _service.CreateTodo(new Todo { Title = "Test1" });
        _service.CreateTodo(new Todo { Title = "Test2" });

        // Act
        var result = _service.GetAllTodos();

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Count >= 2);
    }

    [Fact]
    public void GetTodoById_ShouldReturnCorrectTodo()
    {
        // Arrange
        var created = _service.CreateTodo(new Todo { Title = "FindMe" });

        // Act
        var result = _service.GetTodoById(created.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("FindMe", result.Title);
    }

    [Fact]
    public void UpdateTodo_ShouldUpdateValues()
    {
        // Arrange
        var created = _service.CreateTodo(new Todo { Title = "Old" });

        var updatedTodo = new Todo
        {
            Title = "New",
            Description = "Updated",
            IsCompleted = true
        };

        // Act
        var result = _service.UpdateTodo(created.Id, updatedTodo);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New", result.Title);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public void DeleteTodo_ShouldReturnTrue_WhenExists()
    {
        // Arrange
        var created = _service.CreateTodo(new Todo { Title = "DeleteMe" });

        // Act
        var result = _service.DeleteTodo(created.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void DeleteTodo_ShouldReturnFalse_WhenNotExists()
    {
        // Act
        var result = _service.DeleteTodo(999);

        // Assert
        Assert.False(result);
    }

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }
}