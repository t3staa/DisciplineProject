using DisciplineProject.Dto.Task;
using DisciplineProject.Models;

namespace DisciplineProject.Services.Task
{
    public interface ITaskInterface
    {
        Task<ResponseModel<List<TaskModel>>> ListTasks();
        Task<ResponseModel<TaskModel>> GetTaskById(int idTask);
        Task<ResponseModel<List<TaskModel>>> GetTaskByIdUser(int idUser);
        Task<ResponseModel<List<TaskModel>>> CreateTask(CreateTaskDto createTaskDto);
        Task<ResponseModel<List<TaskModel>>> UpdateTask (UpdateTaskDto updateTaskDto);
        Task<ResponseModel<List<TaskModel>>> DeleteTask(int idTask);
    }
}
