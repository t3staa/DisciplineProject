using DisciplineProject.Models;
using DisciplineProject.Services.Task;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DisciplineProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly ITaskInterface _taskInterface;
        public TaskController(ITaskInterface taskInterface)
        {
            _taskInterface = taskInterface;
        }

        [HttpGet("ListTasks")]
        public async Task<ActionResult<ResponseModel<List<TaskModel>>>> ListTasks()
        {
            var tasks = await _taskInterface.ListTasks();
            return Ok(tasks);
        }

        [HttpGet("GetTaskById/{idTask}")]
        public async Task<ActionResult<ResponseModel<TaskModel>>> GetTaskById(int idTask)
        {
            var task = await _taskInterface.GetTaskById(idTask);

            return Ok(task);
        }
    }
}
