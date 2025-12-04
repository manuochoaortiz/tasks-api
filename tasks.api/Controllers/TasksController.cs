using Microsoft.AspNetCore.Mvc;
using tasks.api.Models;

namespace tasks.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        public static List<TodoItem> tasks = new List<TodoItem>();

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TodoItem>), 200)]
        public ActionResult<IEnumerable<TodoItem>> Get() =>
            Ok(tasks.ToArray());


        [HttpGet("{id}", Name = "GetById")]
        [ProducesResponseType(typeof(TodoItem), 200)]
        [ProducesResponseType(404)]
        public ActionResult<TodoItem> GetById(int id)
        {
            var item = tasks.First(t=>t.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        [ProducesResponseType(typeof(TodoItem), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        public ActionResult<TodoItem> Create([FromBody] TodoItem dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (tasks.Exists(t => t.Title == dto.Title))
            {
                return Conflict(new { message = "Task already exists" });
            }

            dto.Id = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;
            tasks.Add(dto);
            return CreatedAtRoute("GetById", new { id = dto.Id }, dto);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult Complete(int id)
        {
            if (!tasks.Exists(t => t.Id == id))
            {
                return NotFound(new { message = "Task not found" });
            }
            tasks.First(t => t.Id == id).Completed = true;
            return NoContent();
        }
    }
}
