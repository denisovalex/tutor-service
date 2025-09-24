using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TutorService.Application.Services;

namespace TutorService.Api.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/[controller]")]
	public class StudentController : ControllerBase
	{
		private readonly StudentService _service;

		public StudentController(StudentService studentService)
		{
			_service = studentService;
		}

		// POST api/Student/Create
		[HttpPost("Create")]
		public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request)
		{
			int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

			var studentId = await _service.CreateStudentAsync(userId, request.Name, request.IsActive);
			return Created(string.Empty, studentId);
		}

		// GET api/Student/GetAll
		[HttpGet("GelAll")]
		public async Task<IActionResult> GetAllStudents()
		{
			int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

			var students = await _service.GetAllStudentsAsync(userId);
			return Ok(students);
		}

		// PUT api/Student/Update/5
		[HttpPut("Update/{id}")]
		public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
		{
			int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

			await _service.UpdateStudentAsync(userId, id, request.Name, request.IsActive);
			return NoContent();
		}

		// DELETE api/Student/Delete/5
		[HttpDelete("Delete/{id}")]
		public async Task<IActionResult> DeleteStudent(int id)
		{
			var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
			
			await _service.DeleteStudentAsync(userId, id);
			return NoContent();
		}
	}

	public record CreateStudentRequest(string Name, bool IsActive);
	public record UpdateStudentRequest(string Name, bool IsActive);
}
