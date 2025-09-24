using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TutorService.Application.Services;

namespace TutorService.Api.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/[controller]")]
	public class CompletedLessonController : ControllerBase
	{
		private readonly CompletedLessonService _service;

		public CompletedLessonController(CompletedLessonService service)
		{
			_service = service;
		}

		// POST: api/CompletedLesson/Create
		[HttpPost("Create")]
		public async Task<IActionResult> CreateCompletedLesson([FromBody] CreateCompletedLessonRequest request)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			var lessonId = await _service.CreateCompletedLessonAsync(
				userId,
				request.StudentId,
				request.Subject,
				request.StartTime,
				request.DurationMinutes,
				request.Topic,
				request.QuestionsStudied,
				request.Difficulties,
				request.Price);
			return Created(string.Empty, lessonId);
		}

		// GET: api/CompletedLesson/GetAll?from=2024-01-01&to=2024-12-31&subject=Math&studentId=5
		[HttpGet("GetAll")]
		public async Task<IActionResult> GetAllCompletedLessons(
			[FromQuery] DateTime? from,
			[FromQuery] DateTime? to,
			[FromQuery] string? subject,
			[FromQuery] int? studentId)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			var lessons = await _service.GetAllCompletedLessonsAsync(userId, from, to, subject, studentId);
			return Ok(lessons);
		}

		// PUT: api/CompletedLesson/Update/5
		[HttpPut("Update/{id}")]
		public async Task<IActionResult> UpdateCompletedLesson(int id, [FromBody] UpdateCompletedLessonRequest request)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			await _service.UpdateCompletedLessonAsync(
				userId,
				id,
				request.Subject,
				request.StartTime,
				request.DurationMinutes,
				request.Topic,
				request.QuestionsStudied,
				request.Difficulties,
				request.Price);
			return NoContent();
		}

		// DELETE: api/CompletedLesson/Delete/5
		[HttpDelete("Delete/{id}")]
		public async Task<IActionResult> DeleteCompletedLesson(int id)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
			await _service.DeleteCompletedLessonAsync(userId, id);
			return NoContent();
		}

		// GET: api/CompletedLesson/GetStats
		[HttpGet("GetStats")]
		public async Task<IActionResult> GetStats(
			[FromQuery] DateTime? from,
			[FromQuery] DateTime? to,
			[FromQuery] string? subject,
			[FromQuery] int? studentId)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			var stats = await _service.GetCompletedLessonsStatsAsync(userId, from, to, subject, studentId);
			return Ok(stats);
		}
	}

	public record CreateCompletedLessonRequest(
		int StudentId,
		string Subject,
		DateTime StartTime,
		int DurationMinutes,
		string Topic,
		string QuestionsStudied,
		string Difficulties,
		decimal Price);

	public record UpdateCompletedLessonRequest(
		string Subject,
		DateTime StartTime,
		int DurationMinutes,
		string Topic,
		string QuestionsStudied,
		string Difficulties,
		decimal Price);
}
