using DisciplineProject.Data;
using DisciplineProject.Dto.Task;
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

        public async Task<ResponseModel<List<TaskModel>>> GetTaskByIdUser(int idUser)
        {
            ResponseModel<List<TaskModel>> response = new ResponseModel<List<TaskModel>>();

            try
            {
                var task = await _context.Tasks
                    .Include(u => u.User)
                    .Where(TaskDb => TaskDb.User.Id == idUser)
                    .ToListAsync();

                if (task == null)
                {
                    response.Message = "Nenhuma tarefa localizada!";
                    response.Status = true;

                    return response;
                }

                response.Data = task;
                response.Message = "Tarefas localizadas com sucesso!";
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

        public async Task<ResponseModel<List<TaskModel>>> CreateTask(CreateTaskDto createTaskDto)
        {
            ResponseModel<List<TaskModel>> response = new ResponseModel<List<TaskModel>>();

            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(userDb => userDb.Id == createTaskDto.User.Id);

                if (user == null)
                {
                    response.Message = "Nenhum registro de usuário localizado!";
                    response.Status = true;

                    return response;
                }

                var task = new TaskModel()
                {
                    Title = createTaskDto.Title,
                    Description = createTaskDto.Description,
                    User = user,
                    Is_completed = createTaskDto.Is_completed,
                    Date = createTaskDto.Date,
                    Created_at = DateTime.UtcNow,
                    Updated_at = DateTime.UtcNow
                };

                _context.Add(task);
                await _context.SaveChangesAsync();

                response.Data = await _context.Tasks
                    .Include(u => u.User)
                    .ToListAsync();
                response.Message = "Tarefa criada com sucesso!";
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

        public async Task<ResponseModel<List<TaskModel>>> UpdateTask(UpdateTaskDto updateTaskDto)
        {
            ResponseModel<List<TaskModel>> response = new ResponseModel<List<TaskModel>>();

            try
            {
                var task = await _context.Tasks
                    .Include(u => u.User)
                    .FirstOrDefaultAsync(taskDb => taskDb.Id == updateTaskDto.Id);

                var user = await _context.Users
                    .FirstOrDefaultAsync(UserDb => UserDb.Id == updateTaskDto.User.Id);

                if (task == null) 
                {
                    response.Message = "Nenhuma tarefa localizada!";
                    response.Status = true;

                    return response;
                }

                if (user == null)
                {
                    response.Message = "Nenhum usuário localizado!";
                    response.Status = true;

                    return response;
                }

                task.Title = updateTaskDto.Title;
                task.Description = updateTaskDto.Description;
                task.User = user;
                task.Is_completed = updateTaskDto.Is_completed;
                task.Date = updateTaskDto.Date;
                task.Updated_at = DateTime.UtcNow;

                _context.Update(task);
                await _context.SaveChangesAsync();

                response.Data = await _context.Tasks.ToListAsync();
                response.Message = "Tarefa editada com sucesso!";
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

        public async Task<ResponseModel<List<TaskModel>>> DeleteTask(int idTask)
        {
            ResponseModel<List<TaskModel>> response = new ResponseModel<List<TaskModel>>();

            try
            {
                var task = await _context.Tasks
                    .FirstOrDefaultAsync(taskDb => taskDb.Id == idTask);

                if (task == null)
                {
                    response.Message = "Nenhuma tarefa localizada!";
                    response.Status = true;

                    return response;
                }

                _context.Remove(task);
                await _context.SaveChangesAsync();

                response.Data = await _context.Tasks.ToListAsync();
                response.Message = "Tarefa deletada com sucesso!";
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
