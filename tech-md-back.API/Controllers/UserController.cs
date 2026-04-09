using Microsoft.AspNetCore.Mvc;
using tech_md_back.Domain;
using tech_md_back.Models.User;

namespace tech_md_back.API.Controllers
{
  [Route("api/user")]
  [ApiController]
  public class UserController : ControllerBase
  {
    private static List<User> _users = new();
    private static int _nextId = 1;

    [HttpGet("all")]
    public IActionResult GetAllUsers()
    {
      return Ok(_users);
    }

    [HttpGet("{id}")]
    public IActionResult GetUserByID(int id) { 
      var user = _users.FirstOrDefault(u => u.Id == id);

      if (user == null) {
        return NotFound(new { Message = $"User with ID {id} not found"});
      }

      return Ok(user);
    }

    //[HttpPost]
    //public IActionResult CreateUser([FromBody] User user)
    //{
    //  user.Id = _nextId++;
    //  user.CreatedAt = DateTime.Now;

    //  _users.Add(user);

    //  return Created($"api/user/{user.Id}", user);
    //}

    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
    {
      var existingUser = _users.FirstOrDefault(u => u.Id == id);
      if (existingUser == null) {
        return NotFound(new { Message = $"User with ID {id} not found"});
      }
      existingUser.Username = updatedUser.Username;
      existingUser.Email = updatedUser.Email;
      return Ok(existingUser);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
      var user = _users.FirstOrDefault(u => u.Id == id);
      if (user == null) {
        return NotFound(new { Message = $"User with ID {id} not found"});
      }
      _users.Remove(user);
      return NoContent();
    }

    [HttpPost("register")]
    public IActionResult RegisterUser([FromBody] UserRegisterData data)
    {
      if (string.IsNullOrWhiteSpace(data.Username) || string.IsNullOrWhiteSpace(data.Password))
      {
        return BadRequest(new { Message = "Username and Password are required" });
      }

      var existingUser = _users.FirstOrDefault(u => u.Username == data.Username);
      if (existingUser != null) {
        return BadRequest(new { Message = "User already exists" });
      }

      var user = new User
      {
        Id = _nextId++,
        Username = data.Username,
        Password = data.Password, // должно быть захешировано
        RegisteredOn = DateTime.Now
      };

      _users.Add(user);

      return Created($"api/user/{user.Id}", new
      {
        user.Id,
        user.Username
      });
    }

    [HttpPost("login")]
    public IActionResult LoginUser([FromBody] UserLoginData data)
    {
      var existingUser = _users.FirstOrDefault(u => u.Username == data.Username 
                                                 && u.Password == data.Password); //по идее тоже как-то будет хешироваться
      
      if (existingUser == null)
      {
        return Unauthorized(new { Message = "Invalid username or password" });
      }

      return Ok(new
      {
        //existingUser.Id,
        //existingUser.Username
        Message = $"Welcome back, {existingUser.Username}!"
      });
    }
  }
}
