using DisciplineProject.Models;
using DisciplineProject.Dto.User;

namespace DisciplineProject.Services.User
{
    public interface IUserInterface
    {
        // Criando o metodo de listar todos usuarios do tipo task (Async), de retorno responseModel e o responseModel vai ser do tipo de List UserModel
        Task<ResponseModel<List<UserModel>>> ListUsers();
        // Busca o usuario pelo id
        Task<ResponseModel<UserModel>> GetUserById(int idUser);

        // Buscar usuario a partir do id task
        Task<ResponseModel<UserModel>> GetUserByTaskId(int idTask);

        // Criar novo usuario
        Task<ResponseModel<List<UserModel>>> CreateUser(CreateUserDto createUserDto);

        // Editar usuário
        Task<ResponseModel<List<UserModel>>> UpdateUser(UpdateUserDto updateUserDto);

        // Remover usuario
        Task<ResponseModel<List<UserModel>>> DeleteUser(int idUser);
    }
}
