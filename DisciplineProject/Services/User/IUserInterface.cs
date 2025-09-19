using DisciplineProject.Models;

namespace DisciplineProject.Services.User
{
    public interface IUserInterface
    {
        // Criando o metodo de listar todos usuarios do tipo task (Async), de retorno responseModel e o responseModel vai ser do tipo de List UserModel
        Task<ResponseModel<List<UserModel>>> ListUsers();
        // Busca o usuario pelo id
        Task<ResponseModel<UserModel>> GetUserById(int idUser);

        // Buscar usuario a partir do id task
        Task<ResponseModel<UserModel>> GetUserByTaskId(int taskId);

    }
}
