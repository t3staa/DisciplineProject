using DisciplineProject.Data;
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
        public Task<ResponseModel<UserModel>> GetUserById(int idUser)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseModel<UserModel>> GetUserByTaskId(int taskId)
        {
            throw new NotImplementedException();
        }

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
    }
}
