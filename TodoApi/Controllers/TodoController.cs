using Microsoft.AspNetCore.Mvc;
using TodoApi.Interfaces;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateTodoRequest request)
        {
            var todo = new Todo
            {
                Title = request.Title,
                Description = request.Description,
                IsCompleted = false
            };

            var result = _todoService.CreateTodo(todo);

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

  
        [HttpGet]
        public IActionResult GetAll()
        {
            var todos = _todoService.GetAllTodos();
            return Ok(todos);
        }

       
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _todoService.GetTodoById(id);

            if (todo == null)
                return NotFound();

            return Ok(todo);
        }

       
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateTodoRequest request)
        {
            var existing = _todoService.GetTodoById(id);

            if (existing == null)
                return NotFound();

            var todo = new Todo
            {
                Title = request.Title,
                Description = request.Description,
                IsCompleted = request.IsCompleted
            };

            var updated = _todoService.UpdateTodo(id, todo);

            return Ok(updated);
        }

      
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _todoService.DeleteTodo(id);

            if (!deleted)
                return NotFound();

            return NoContent(); 
        }
    }
}