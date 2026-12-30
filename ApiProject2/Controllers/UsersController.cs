using ApiProject2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject2.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly List<User> _users;
        public UsersController()
        {
            _users = new List<User>
            {
                new User { Id = 1, Name = "Ali", DateOfBirth = new DateOnly(1990, 1, 1) },
                new User { Id = 2, Name = "John", DateOfBirth = new DateOnly(1985, 5, 15) },
                new User { Id = 3, Name = "Jane", DateOfBirth = new DateOnly(1992, 10, 30) }
            };
        }
        
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _users;
            if (users == null || users.Count == 0)
                return Ok("there is no users");

            return Ok(_users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user ID.");

            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("User data is required.");
            
            var newUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if(newUser == null)
            {
                _users.Add(user);
                return Ok("User created!");
            }

            return BadRequest($"User With ID#{user.Id} i s alreadt exists");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser([FromRoute] int id, [FromBody] User user)
        {
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user ID.");

            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            _users.Remove(user);

            return Ok($"User deleted successfully. {user.Name}");
        }
    }
}
