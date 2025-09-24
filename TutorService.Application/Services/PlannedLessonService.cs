using TutorService.Domain.Entities;
using TutorService.Domain.RepositoryInterfaces;

namespace TutorService.Application.Services
{
	public class PlannedLessonService
	{
		private readonly IPlannedLessonRepository _plannedLessons;
		private readonly ICompletedLessonRepository _completedLessons;
		private readonly IStudentRepository _students;

		public PlannedLessonService(
			IPlannedLessonRepository plannedLessons,
			ICompletedLessonRepository completedLessons,
			IStudentRepository students)
		{
			_plannedLessons = plannedLessons;
			_completedLessons = completedLessons;
			_students = students;
		}

		public async Task<int> CreatePlannedLessonAsync(
			int userId, int studentId, string subject,
			DateTime startTime, int duration)
		{
			var student = await _students.GetByIdAsync(studentId);
			if (student == null || student.UserId != userId)
				throw new UnauthorizedAccessException("Student not found or access denied.");

			var lesson = new PlannedLesson
			{
				UserId = userId,
				StudentId = studentId,
				Subject = subject,
				StartTime = DateTime.SpecifyKind(startTime, DateTimeKind.Utc),
				DurationMinutes = duration
			};

			await _plannedLessons.AddAsync(lesson);
			return lesson.Id;
		}

		public async Task<IEnumerable<PlannedLessonDto>> GetAllPlannedLessonsAsync(int userId)
		{
			var lessons = await _plannedLessons.GetByUserIdAsync(userId);

			return lessons.Select(l => new PlannedLessonDto(
				l.Id,
				l.Subject,
				l.StartTime,
				l.DurationMinutes,
				l.NotifyEnabled,
				l.StudentId
				));
		}

		public async Task UpdatePlannedLessonAsync(
			int userId, int lessonId, string subject,
			DateTime startTime, int duration)
		{
			var lesson = await _plannedLessons.GetByIdAsync(lessonId);
			if (lesson == null || lesson.UserId != userId)
				throw new UnauthorizedAccessException("Lesson not found or access denied.");

			lesson.Subject = subject;
			lesson.StartTime = DateTime.SpecifyKind(startTime, DateTimeKind.Utc);
			lesson.DurationMinutes = duration;

			await _plannedLessons.UpdateAsync(lesson);
		}

		public async Task DeletePlannedLessonAsync(int userId, int lessonId)
		{
			var lesson = await _plannedLessons.GetByIdAsync(lessonId);
			if (lesson == null || lesson.UserId != userId)
				throw new UnauthorizedAccessException("Lesson not found or access denied.");

			await _plannedLessons.DeleteAsync(lessonId);
		}

		public async Task<int> ConvertToCompletedLessonAsync(
			int userId, int plannedLessonId, string topic,
			string questionsStudied, string difficulties, decimal price)
		{
			var planned = await _plannedLessons.GetByIdAsync(plannedLessonId);
			if (planned == null || planned.UserId != userId)
				throw new UnauthorizedAccessException("Lesson not found or access denied.");

			var completed = new CompletedLesson
			{
				UserId = userId,
				StudentId = planned.StudentId,
				Subject = planned.Subject,
				StartTime = planned.StartTime,
				DurationMinutes = planned.DurationMinutes,
				Topic = topic,
				QuestionsStudied = questionsStudied,
				Difficulties = difficulties,
				Price = price
			};

			await _completedLessons.AddAsync(completed);
			await _plannedLessons.DeleteAsync(plannedLessonId);

			return completed.Id;
		}
	}

	public record PlannedLessonDto(int Id, 
		string Subject, 
		DateTime StartTime, 
		int DurationMinutes, 
		bool NotifyEnabled, 
		int StudentId);
}
