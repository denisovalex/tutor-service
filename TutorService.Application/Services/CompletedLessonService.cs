using TutorService.Domain.Entities;
using TutorService.Domain.RepositoryInterfaces;

namespace TutorService.Application.Services
{
	public class CompletedLessonService
	{
		private readonly ICompletedLessonRepository _completedLessons;
		private readonly IStudentRepository _students;

		public CompletedLessonService(
			ICompletedLessonRepository completedLessons,
			IStudentRepository students)
		{
			_completedLessons = completedLessons;
			_students = students;
		}

		public async Task<int> CreateCompletedLessonAsync(
			int userId, int studentId, string subject,
			DateTime startTime, int duration,
			string topic, string questionsStudied,
			string difficulties, decimal price)
		{
			var student = await _students.GetByIdAsync(studentId);
			if (student == null || student.UserId != userId)
				throw new UnauthorizedAccessException("Student not found or access denied.");

			var lesson = new CompletedLesson
			{
				UserId = userId,
				StudentId = studentId,
				Subject = subject,
				StartTime = startTime,
				DurationMinutes = duration,
				Topic = topic,
				QuestionsStudied = questionsStudied,
				Difficulties = difficulties,
				Price = price
			};

			await _completedLessons.AddAsync(lesson);
			return lesson.Id;
		}

		public async Task<IEnumerable<CompletedLessonDto>> GetAllCompletedLessonsAsync(
			int userId, DateTime? from = null, DateTime? to = null,
			string? subject = null, int? studentId = null)
		{
			var lessons = await _completedLessons.GetByUserIdAsync(userId);

			return lessons
				.Where(l =>
					(!from.HasValue || l.StartTime >= from.Value) &&
					(!to.HasValue || l.StartTime <= to.Value) &&
					(subject == null || l.Subject == subject) &&
					(!studentId.HasValue || l.StudentId == studentId.Value))
				.Select(l => new CompletedLessonDto(
					l.Id,
					l.Subject,
					l.StartTime,
					l.DurationMinutes,
					l.Topic,
					l.QuestionsStudied,
					l.Difficulties,
					l.Price,
					l.StudentId
				));
		}

		public async Task UpdateCompletedLessonAsync(
			int userId, int lessonId, string subject,
			DateTime startTime, int duration,
			string topic, string questionsStudied,
			string difficulties, decimal price)
		{
			var lesson = await _completedLessons.GetByIdAsync(lessonId);
			if (lesson == null || lesson.UserId != userId)
				throw new UnauthorizedAccessException("Lesson not found or access denied.");

			lesson.Subject = subject;
			lesson.StartTime = startTime;
			lesson.DurationMinutes = duration;
			lesson.Topic = topic;
			lesson.QuestionsStudied = questionsStudied;
			lesson.Difficulties = difficulties;
			lesson.Price = price;

			await _completedLessons.UpdateAsync(lesson);
		}

		public async Task DeleteCompletedLessonAsync(int userId, int lessonId)
		{
			var lesson = await _completedLessons.GetByIdAsync(lessonId);
			if (lesson == null || lesson.UserId != userId)
				throw new UnauthorizedAccessException("Lesson not found or access denied.");

			await _completedLessons.DeleteAsync(lessonId);
		}

		public async Task<CompletedLessonStatsDto> GetCompletedLessonsStatsAsync(
			int userId, DateTime? from = null, DateTime? to = null,
			string? subject = null, int? studentId = null)
		{
			var filtered = await GetAllCompletedLessonsAsync(userId, from, to, subject, studentId);
			return new CompletedLessonStatsDto(filtered.Count(), filtered.Sum(l => l.Price));
		}
	}
	
	public record CompletedLessonDto(
		int Id, 
		string Subject, 
		DateTime StartTime, 
		int DurationMinutes, 
		string Topic,
		string QuestionsStudied,
		string Difficulties,
		decimal Price,
		int StudentId);

	public record CompletedLessonStatsDto(int Count, decimal TotalCost);
}
