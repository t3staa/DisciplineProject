using DisciplineProject.Dto.User;
using DisciplineProject.Models;
using DisciplineProject.Services.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DisciplineProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        // Injeção de dependencia
        private readonly IUserInterface _userInterface;
        public UserController(IUserInterface userInterface)
        {
            _userInterface = userInterface;
        }

        // Dizendo qual o tipo do meu metodo, nesse caso é um get, e nomeando ele como ListUsers
        [HttpGet("ListUsers")]
        public async Task<ActionResult<ResponseModel<List<UserModel>>>> ListUsers()
        {
            var users = await _userInterface.ListUsers();

            return Ok(users);
        }

        [HttpGet("GetUserById/{idUser}")]
        public async Task<ActionResult<ResponseModel<UserModel>>> GetUserById(int idUser)
        {
            var user = await _userInterface.GetUserById(idUser);

            return Ok(user);
        }

        [HttpGet("GetUserByTaskId/{idTask}")]
        public async Task<ActionResult<ResponseModel<UserModel>>> GetUserByTaskId(int idTask)
        {
            var user = await _userInterface.GetUserByTaskId(idTask);

            return Ok(user);
        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult<ResponseModel<List<UserModel>>>> CreateUser(CreateUserDto createUserDto)
        {
            var users = await _userInterface.CreateUser(createUserDto);

            return Ok(users);
        }

        [HttpPut("UpdateUser")]
        public async Task<ActionResult<ResponseModel<List<UserModel>>>> UpdateUser(UpdateUserDto updateUserDto)
        {
            var users = await _userInterface.UpdateUser(updateUserDto);
            return Ok(users);
        }

        [HttpDelete("DeleteUser")]
        public async Task<ActionResult<ResponseModel<List<UserModel>>>> DeleteUser(int idUser)
        {
            var users = await _userInterface.DeleteUser(idUser);
            return Ok(users);
        }
    }
}
