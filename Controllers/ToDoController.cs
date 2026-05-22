using Microsoft.AspNetCore.Mvc;
using ToDoList.Models;
using ToDoList.Services.Interfaces;

namespace ToDoList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoService _toDoService;

        public ToDoController(IToDoService toDoService) => _toDoService = toDoService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ToDoItem>>> GetAllToDos()
        {
            return Ok(await _toDoService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ToDoItem>> GetToDoById(int id)
        {
            var toDoItem = await _toDoService.GetByIdAsync(id);
            if (toDoItem is null)
                return NotFound();
            return Ok(toDoItem);
        }

        [HttpPost]
        public async Task<ActionResult<ToDoItem>> CreateToDo(ToDoItem toDoItem)
        {
            await _toDoService.CreateAsync(toDoItem);
            return CreatedAtAction(nameof(GetToDoById), new { id = toDoItem.Id }, toDoItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateToDo(int id, ToDoItem toDoItem)
        {
            if (id != toDoItem.Id)
                return BadRequest();
            var existingToDo = await _toDoService.GetByIdAsync(id);
            if (existingToDo is null)
                return NotFound();
            await _toDoService.UpdateAsync(toDoItem);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteToDo(int id)
        {
            var existingToDo = await _toDoService.GetByIdAsync(id);
            if (existingToDo is null)
                return NotFound();
            await _toDoService.DeleteAsync(id);
            return NoContent();
        }
    }
}
