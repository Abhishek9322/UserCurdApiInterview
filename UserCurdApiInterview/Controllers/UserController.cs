using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserCurdApiInterview.Model;
using UserCurdApiInterview.Repository.Interfaces;

namespace UserCurdApiInterview.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
             
        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAllUser()
        {
            
            return await _userRepository.GetAlluserAsync();

        }


        [HttpGet("{id}")]
        public async Task<ActionResult<User>>GetUserById(int id)
        {
            var users = await _userRepository.GetUserById(id);

            if (users == null)
                return NotFound();

            return Ok(users);

        }

        [HttpPost]
        public async Task<ActionResult<User>>Create(User users)
        {

            var createuser=await _userRepository.AddUserAsync(users);

            return CreatedAtAction(nameof(GetUserById), new { id = createuser.Id }, createuser);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Updateuser(int id,User users)
        {
            users.Id = id;

            var updateuser=await _userRepository.UpdateUserAsync(users);

            if (updateuser == null)
                return NotFound();

            return Ok(updateuser);


        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteuser(int id)
        {

            var deleteuser = await _userRepository.DeleteUserAsync(id);

            if(!deleteuser)
                return NotFound();

            return NoContent();

        }

      
    }
}
