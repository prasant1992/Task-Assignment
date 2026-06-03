using Microsoft.AspNetCore.Mvc;
using TaskAssignment.Application.Dtos;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaskAssignment.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TaskItemsController : ControllerBase
    {
        private readonly TaskServices _taskServices;

        public TaskItemsController(TaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _taskServices.GetAllToDoItems());
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] TaskItemDto item)
        {
            var addedItem = await _taskServices.AddToDoItem(item);
            if (addedItem is null) return BadRequest("Unable to add item");
            return Ok(addedItem);
        }


        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskServices.DeleteToDoItem(id);
            if (!result) return NotFound();
            return Ok(result);
        }
    }
}
