using TutorService.Domain.Entities;

namespace TutorService.Domain.RepositoryInterfaces
{
	public interface ICompletedLessonRepository
	{
		Task<CompletedLesson?> GetByIdAsync(int id);
		Task<IEnumerable<CompletedLesson>> GetByUserIdAsync(int userId);
		Task AddAsync(CompletedLesson lesson);
		Task UpdateAsync(CompletedLesson lesson);
		Task DeleteAsync(int id);
	}
}
