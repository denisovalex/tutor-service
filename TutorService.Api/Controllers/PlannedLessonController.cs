using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TutorService.Application.Services;
using TutorService.Domain.Entities;

namespace TutorService.Api.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/[controller]")]
	public class PlannedLessonController : ControllerBase
	{
		private readonly PlannedLessonService _service;

		public PlannedLessonController(PlannedLessonService service)
		{
			_service = service;
		}

		// POST: api/PlannedLesson/Create
		[HttpPost("Create")]
		public async Task<IActionResult> CreatePlannedLesson([FromBody] CreatePlannedLessonRequest request)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			var lessonId = await _service.CreatePlannedLessonAsync(
				userId,
				request.StudentId,
				request.Subject,
				request.StartTime,
				request.DurationMinutes);
			return Created(string.Empty, lessonId);
		}

		// GET: api/PlannedLesson/GetAll
		[HttpGet("GelAll")]
		public async Task<IActionResult> GetAllPlannedLessons()
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
			var lessons = await _service.GetAllPlannedLessonsAsync(userId);
			return Ok(lessons);
		}

		// PUT: api/PlannedLesson/Update/5
		[HttpPut("Update/{id}")]
		public async Task<IActionResult> UpdatePlannedLesson(int id, [FromBody] UpdatePlannedLessonRequest request)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			await _service.UpdatePlannedLessonAsync(
				userId,
				id,
				request.Subject,
				request.StartTime,
				request.DurationMinutes);
			return NoContent();
		}

		// DELETE api/PlannedLesson/Delete/5
		[HttpDelete("Delete/{id}")]
		public async Task<IActionResult> DeletePlannedLesson(int id)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			await _service.DeletePlannedLessonAsync(userId, id);
			return NoContent();
		}

		// POST: api/PlannedLesson/ConvertToCompleted/5
		[HttpPost("ConvertToCompleted/{id}")]
		public async Task<IActionResult> ConvertToCompletedLesson(int id, [FromBody] ConvertToCompletedLessonRequest request)
		{
			var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

			var completedId = await _service.ConvertToCompletedLessonAsync(
				userId,
				id,
				request.Topic,
				request.QuestionsStudied,
				request.Difficulties,
				request.Price);
			return Created(string.Empty, completedId);
		}
	}

	public record CreatePlannedLessonRequest(
		int StudentId,
		string Subject,
		DateTime StartTime,
		int DurationMinutes);

	public record UpdatePlannedLessonRequest(
		string Subject,
		DateTime StartTime,
		int DurationMinutes);

	public record ConvertToCompletedLessonRequest(
		string Topic,
		string QuestionsStudied,
		string Difficulties,
		decimal Price);
}
