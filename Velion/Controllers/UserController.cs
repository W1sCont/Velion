using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Application.DTO;

namespace Velion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpPost("login")] 
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            var user = await userService.LoginAsync(login);
            return user is not null ? Ok(user) : Unauthorized();
        }
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await userService.GetAllUsersAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await userService.GetUserByIdAsync(id);
            return user is not null ? Ok(user) : NotFound();
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RegistrationDTO user)
        {
            await userService.AddUserAsync(user);
            return CreatedAtAction(nameof(GetById), user);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateUserDTO user)
        {

            var updatedUser = await userService.UpdateUserAsync(user);
            return updatedUser is not null ? Ok(updatedUser) : NotFound();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await userService.DeleteUserAsync(id);
            return NoContent();
        }
    }
}
