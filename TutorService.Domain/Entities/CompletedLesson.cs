namespace TutorService.Domain.Entities
{
	public class CompletedLesson : IEntity
	{
		public int Id { get; set; }
		public string Subject { get; set; } = string.Empty;
		public DateTime StartTime { get; set; }
		public int DurationMinutes { get; set; }
		public string Topic { get; set; } = string.Empty;
		public string QuestionsStudied { get; set; } = string.Empty;
		public string Difficulties { get; set; } = string.Empty;
		public decimal Price { get; set; }

		// FKs
		public int UserId { get; set; }
		public int StudentId { get; set; }

		// Navigation properties
		public Student Student { get; set; } = null!;
	}
}
