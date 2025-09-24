using TutorService.Domain.Entities;

namespace TutorService.Domain.RepositoryInterfaces
{
	public interface IPlannedLessonRepository
	{
		Task<PlannedLesson?> GetByIdAsync(int id);
		Task<IEnumerable<PlannedLesson>> GetByUserIdAsync(int userId);
		Task AddAsync(PlannedLesson lesson);
		Task UpdateAsync(PlannedLesson lesson);
		Task DeleteAsync(int id);
	}
}
