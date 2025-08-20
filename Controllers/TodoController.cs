using Microsoft.AspNetCore.Mvc;
using todolist_api.Models;

namespace todolist_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<Todo> todos = new List<Todo>
        {
            new Todo { Id = 1, Name = "Belajar ASP.NET Core", IsComplete = false },
            new Todo { Id = 2, Name = "Latihan Postman", IsComplete = true }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Todo>> GetAll()
        {
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public ActionResult<Todo> GetById(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        [HttpPost]
        public ActionResult<Todo> Create(Todo item)
        {
            item.Id = todos.Count + 1;
            todos.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Todo updated)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return NotFound();

            todo.Name = updated.Name;
            todo.IsComplete = updated.IsComplete;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return NotFound();

            todos.Remove(todo);
            return NoContent();
        }
    }
}
