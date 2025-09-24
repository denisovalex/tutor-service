using TutorService.Domain.Entities;

namespace TutorService.Domain.RepositoryInterfaces
{
	public interface IStudentRepository
	{
		Task<Student?> GetByIdAsync(int id);
		Task<IEnumerable<Student>> GetByUserIdAsync(int userId);
		Task AddAsync(Student student);
		Task UpdateAsync(Student student);
		Task DeleteAsync(int id);
	}
}
