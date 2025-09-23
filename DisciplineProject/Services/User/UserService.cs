using DisciplineProject.Data;
using DisciplineProject.Dto.User;
using DisciplineProject.Models;
using Microsoft.EntityFrameworkCore;

namespace DisciplineProject.Services.User
{
    public class UserService : IUserInterface
    {

        // Acesso ao contexto para ter acesso ao banco de dados
        private readonly AppDbContext _context;
        public UserService(AppDbContext appDbContext) 
        {
            _context = appDbContext;
        }

        // Implementação dos metodos

        public async Task<ResponseModel<List<UserModel>>> ListUsers()
        {
            ResponseModel<List<UserModel>> response = new ResponseModel<List<UserModel>>();
            try
            {
                var users = await _context.Users.ToListAsync();

                response.Data = users;
                response.Message = "Todos os usuários foram retornados com sucesso!";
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

        public async Task<ResponseModel<UserModel>> GetUserById(int idUser)
        {
            ResponseModel<UserModel> response = new ResponseModel<UserModel>();
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(userDb => userDb.Id == idUser);

                if (user == null)
                {
                    response.Message = "Usuário não localizado!";
                    response.Status = true;

                    return response;
                }

                response.Data = user;
                response.Message = "Usuário localizado com sucesso!";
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

        public async Task<ResponseModel<UserModel>> GetUserByTaskId(int idTask)
        {
            ResponseModel<UserModel> response = new ResponseModel<UserModel>();

            try
            {
                //var user = await _context.Tasks
                //    .Where(task => task.Id == idTask)
                //    .Select(task => task.User) // Acessa a propriedade de navegação User na entidade Task
                //    .FirstOrDefaultAsync();

                var task = await _context.Tasks
                    .Include(u => u.User)
                    .FirstOrDefaultAsync(TaskDb => TaskDb.Id == idTask);

                if (task == null)
                {
                    response.Message = "Usuário não localizado";
                    response.Status = true;

                    return response;
                }

                response.Data = task.User;
                response.Message = "Usuário localizado com sucesso!";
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

        public async Task<ResponseModel<List<UserModel>>> CreateUser(CreateUserDto createUserDto)
        {
            ResponseModel<List<UserModel>> response = new ResponseModel<List<UserModel>>();

            try
            {
                var user = new UserModel()
                {
                    Name = createUserDto.Name,
                    Login = createUserDto.Login,
                    Password = createUserDto.Password,
                    Created_at = DateTime.UtcNow,
                    Updated_at = DateTime.UtcNow
                };

                _context.Add(user);
                await _context.SaveChangesAsync();

                response.Data = await _context.Users.ToListAsync();
                response.Message = "Usuário criado com sucesso!";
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

        public async Task<ResponseModel<List<UserModel>>> UpdateUser(UpdateUserDto updateUserDto)
        {
            ResponseModel<List<UserModel>> response = new ResponseModel<List<UserModel>>();

            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(userDb => userDb.Id == updateUserDto.Id);

                if (user == null)
                {
                    response.Message = "Nenhum usuário localizado!";
                    response.Status = true;

                    return response;
                }

                user.Name = updateUserDto.Name;
                user.Login = updateUserDto.Login;
                user.Password = updateUserDto.Password;
                user.Updated_at = DateTime.UtcNow;

                _context.Update(user);
                await _context.SaveChangesAsync();

                response.Data = await _context.Users.ToListAsync();
                response.Message = "Usuário editado com sucesso!";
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

        public async Task<ResponseModel<List<UserModel>>> DeleteUser(int idUser)
        {
            ResponseModel<List<UserModel>> response = new ResponseModel<List<UserModel>>();

            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(userDb => userDb.Id == idUser);

                if (user == null)
                {
                    response.Message = "Nenhum usuário localizado!";
                    response.Status = true;

                    return response;
                }

                _context.Remove(user);
                await _context.SaveChangesAsync();

                response.Data = await _context.Users.ToListAsync();
                response.Message = "Usuário deletado com sucesso!";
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
