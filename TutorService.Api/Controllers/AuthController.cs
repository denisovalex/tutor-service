using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TutorService.Infrastructure;

namespace TutorService.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly UserManager<TutorServiceUser> _userManager;
		private readonly SignInManager<TutorServiceUser> _signInManager;
		private readonly IConfiguration _config;

		public AuthController(
			UserManager<TutorServiceUser> userManager,
			SignInManager<TutorServiceUser> signInManager,
			IConfiguration config)
		{
			_userManager = userManager;
			_signInManager = signInManager;
			_config = config;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegisterRequest request)
		{
			var user = new TutorServiceUser
			{
				UserName = request.Email,
				Email = request.Email,
				FullName = request.FullName
			};

			var result = await _userManager.CreateAsync(user, request.Password);

			if (!result.Succeeded)
				return BadRequest(result.Errors);

			return Ok("User created successfully");
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginRequest request)
		{
			var user = await _userManager.FindByEmailAsync(request.Email);
			if (user == null) return Unauthorized();

			var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
			if (!result.Succeeded) return Unauthorized();

			var token = GenerateJwtToken(user);

			return Ok(new { token });
		}

		private string GenerateJwtToken(TutorServiceUser user)
		{
			var claims = new[]
			{
			new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
			new Claim(JwtRegisteredClaimNames.Email, user.Email!),
			new Claim("fullName", user.FullName)
		};

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var token = new JwtSecurityToken(
				issuer: _config["Jwt:Issuer"],
				audience: _config["Jwt:Audience"],
				claims: claims,
				expires: DateTime.UtcNow.AddHours(2),
				signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}

	public record RegisterRequest(string Email, string FullName, string Password);
	public record LoginRequest(string Email, string Password);
}
