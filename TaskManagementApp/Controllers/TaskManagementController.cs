using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Dto;
using TaskManagement.Application.Interface;


namespace TaskManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskManagementController : ControllerBase
    {
       private readonly ITaskItemService _taskItemService;

         public TaskManagementController(ITaskItemService taskItemService)
         {
              _taskItemService = taskItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTaskItems()
        {
            var response = await _taskItemService.GetAllTaskItemsAsync();
            return Ok(response);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskItemById(int id)
        {
            var response = await _taskItemService.GetTaskItemByIdAsync(id);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create ([FromBody] TaskItemDto taskItemDto)
        {
            var response = await _taskItemService.CreateTaskItemAsync(taskItemDto);
            return CreatedAtAction(nameof(GetTaskItemById), new { id = response.TaskItemId }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskItemDto taskItemDto)
        {
            var response = await _taskItemService.UpdateTaskItemAsync(id, taskItemDto);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskItemService.DeleteTaskItemAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
}
}








