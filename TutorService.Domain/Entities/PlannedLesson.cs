namespace TutorService.Domain.Entities
{
	public class PlannedLesson : IEntity
	{
		public int Id { get; set; }
		public string Subject { get; set; } = string.Empty;
		public DateTime StartTime { get; set; }
		public int DurationMinutes { get; set; }
		public bool NotifyEnabled { get; set; }

		// FKs
		public int UserId { get; set; }
		public int StudentId { get; set; }

		// Navigation properties
		public Student Student { get; set; } = null!;
	}
}
