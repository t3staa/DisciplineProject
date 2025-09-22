using DisciplineProject.Models;

namespace DisciplineProject.Services.Task
{
    public interface ITaskInterface
    {
        Task<ResponseModel<List<TaskModel>>> ListTasks();
        Task<ResponseModel<TaskModel>> GetTaskById(int idTask);
        Task<ResponseModel<TaskModel>> GetTaskByIdUser(int idUser);
        Task<ResponseModel<List<TaskModel>>> CreateTask();
    }
}
