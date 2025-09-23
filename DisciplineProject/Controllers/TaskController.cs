using DisciplineProject.Dto.Task;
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

        [HttpGet("GetTaskByIdUser/{idUser}")]
        public async Task<ActionResult<ResponseModel<List<TaskModel>>>> GetTaskByIdUser(int idUser)
        {
            var task = await _taskInterface.GetTaskByIdUser(idUser);

            return Ok(task);
        }

        [HttpPost("CreateTask")]
        public async Task<ActionResult<ResponseModel<List<TaskModel>>>> CreateTask(CreateTaskDto createTaskDto)
        {
            var task = await _taskInterface.CreateTask(createTaskDto);

            return Ok(task);
        }

        [HttpPut("UpdateTask")]
        public async Task<ActionResult<ResponseModel<List<TaskModel>>>> UpdateTask(UpdateTaskDto updateTaskDto)
        {
            var task = await _taskInterface.UpdateTask(updateTaskDto);

            return Ok(task);
        }

        [HttpDelete("DeleteTask/{idTask}")]
        public async Task<ActionResult<ResponseModel<List<TaskModel>>>> DeleteTask(int idTask)
        {
            var task = await _taskInterface.DeleteTask(idTask);

            return Ok(task);
        }
    }
}
