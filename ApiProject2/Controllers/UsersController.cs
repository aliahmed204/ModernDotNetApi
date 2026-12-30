using ApiProject2.Data;
using ApiProject2.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiProject2.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppBbContext _context;
        public UsersController(AppBbContext _context)
        {
            this._context = _context;
        }
        
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _context.users;
            if (users == null || users.Count() == 0)
                return Ok("there is no users");

            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("Invalid user ID.");

            var user = _context.users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("User data is required.");
            
            var newUser = _context.users.FirstOrDefault(u => u.Id == user.Id);
            if(newUser == null)
            {
                _context.users.Add(user);
                _context.SaveChanges();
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

            var user = _context.users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found.");

            _context.users.Remove(user);
            _context.SaveChanges();

            return Ok($"User deleted successfully. {user.Name}");
        }
    }
}
