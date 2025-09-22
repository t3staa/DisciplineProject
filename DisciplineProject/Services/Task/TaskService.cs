using DisciplineProject.Data;
using DisciplineProject.Models;
using Microsoft.EntityFrameworkCore;

namespace DisciplineProject.Services.Task
{
    public class TaskService : ITaskInterface
    {
        private readonly AppDbContext _context;
        public TaskService(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<ResponseModel<List<TaskModel>>> ListTasks()
        {
            ResponseModel<List<TaskModel>> response = new ResponseModel<List<TaskModel>>();

            try
            {
                var tasks = await _context.Tasks
                    .Include(u => u.User)
                    .ToListAsync();

                response.Data = tasks;
                response.Message = "Todos as tarefas foram retornadas com sucesso!";
                response.Status = true;

                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;

                return response;
            }
        }
        public async Task<ResponseModel<TaskModel>> GetTaskById(int idTask)
        {
            ResponseModel<TaskModel> response = new ResponseModel<TaskModel>();

            try
            {
                var task = await _context.Tasks
                    .Include(u => u.User)
                    .FirstOrDefaultAsync(taskDb => taskDb.Id == idTask);

                if (task == null)
                {
                    response.Message = "Tarefa não localizada!";
                    response.Status = true;

                    return response;
                }

                response.Data = task;
                response.Message = "Tarefa localizada com sucesso!";
                response.Status = true;

                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;

                return response;
            }
        }

    }
}
