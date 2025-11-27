using Application.DTOs.Common;
using Application.IServices;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{
		
		private readonly IUserService _userService;
		public UserController(	IUserService userService)
		{
			
			_userService = userService;
		}
		[HttpGet]
		public async Task<IActionResult> GetUsers()
		{
			var users = await _userService.GetAllAsync();
			return Ok(users);
		}

		[HttpPost]
		public async Task<IActionResult> CreateUser([FromBody] UserDTO userDTO)
		{
			await _userService.CreateUserAsync(userDTO);
			return Ok(new { message = "User created successfully" });
		}
	}
}
