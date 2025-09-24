namespace TutorService.Domain.Entities
{
	public class Student : IEntity
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public bool IsActive { get; set; }

		// FK
		public int UserId { get; set; }

		// Navigation properties
		public ICollection<PlannedLesson> PlannedLessons { get; set; } = new List<PlannedLesson>();
		public ICollection<CompletedLesson> CompletedLessons { get; set; } = new List<CompletedLesson>();
	}
}
