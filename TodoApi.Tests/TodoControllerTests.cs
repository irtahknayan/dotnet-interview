using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApi.Controllers;
using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Tests;
public class TodoControllerTests
{
    private readonly Mock<ITodoService> _mockService;
    private readonly TodoController _controller;

    public TodoControllerTests()
    {
        _mockService = new Mock<ITodoService>();
        _controller = new TodoController(_mockService.Object);
    }

    [Fact]
    public void GetById_ReturnsOk_WhenTodoExists()
    {
        // Arrange
        var todo = new Todo { Id = 1, Title = "Test" };
        _mockService.Setup(s => s.GetTodoById(1)).Returns(todo);

        // Act
        var result = _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(todo, okResult.Value);
    }

    [Fact]
    public void GetById_ReturnsNotFound_WhenTodoDoesNotExist()
    {
        // Arrange
        _mockService.Setup(s => s.GetTodoById(1)).Returns((Todo)null);

        // Act
        var result = _controller.GetById(1);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Create_ReturnsCreatedResult()
    {
        // Arrange
        var todo = new Todo { Id = 1, Title = "Test" };
        _mockService.Setup(s => s.CreateTodo(It.IsAny<Todo>())).Returns(todo);

        var request = new CreateTodoRequest { Title = "Test" };

        // Act
        var result = _controller.Create(request);

        // Assert
        Assert.IsType<CreatedAtActionResult>(result);
    }
}
