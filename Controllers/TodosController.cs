using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        // In-memory list simulating a database
        private static readonly List<Todo> _todos = new List<Todo>();
        private static int _nextId = 1;

        // GET: api/todos
        [HttpGet]
        public ActionResult<IEnumerable<Todo>> GetTodos()
        {
            return Ok(_todos);
        }

        // POST: api/todos
        [HttpPost]
        public ActionResult<Todo> CreateTodo(Todo todo)
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
            {
                return BadRequest("Title cannot be empty.");
            }

            todo.Id = _nextId++;
            _todos.Add(todo);

            return CreatedAtAction(nameof(GetTodos), new { id = todo.Id }, todo);
        }

        // PUT: api/todos/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTodo(int id, Todo updatedTodo)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            
            if (todo == null)
            {
                return NotFound($"Todo with ID {id} not found.");
            }

            if (string.IsNullOrWhiteSpace(updatedTodo.Title))
            {
                return BadRequest("Title cannot be empty.");
            }

            todo.Title = updatedTodo.Title;
            todo.Completed = updatedTodo.Completed;

            return NoContent();
        }

        // DELETE: api/todos/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTodo(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            
            if (todo == null)
            {
                return NotFound($"Todo with ID {id} not found.");
            }

            _todos.Remove(todo);

            return NoContent();
        }
    }
}
