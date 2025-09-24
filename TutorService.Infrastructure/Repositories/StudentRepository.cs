using Microsoft.EntityFrameworkCore;
using TutorService.Domain.Entities;
using TutorService.Domain.RepositoryInterfaces;

namespace TutorService.Infrastructure.Repositories
{
	public class StudentRepository : IStudentRepository
	{
		private readonly TutorServiceDbContext _db;

		public StudentRepository(TutorServiceDbContext db)
		{
			_db = db;
		}

		public async Task AddAsync(Student student)
		{
			await _db.Students.AddAsync(student);
			await _db.SaveChangesAsync();
		}

		public async Task<Student?> GetByIdAsync(int id)
		{
			return await _db.Students
				.FirstOrDefaultAsync(s => s.Id == id);
		}

		public async Task<IEnumerable<Student>> GetByUserIdAsync(int userId)
		{
			return await _db.Students
				.Where(s => s.UserId == userId)
				.ToListAsync();
		}

		public async Task UpdateAsync(Student student)
		{
			_db.Students.Update(student);
			await _db.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var student = await _db.Students.FindAsync(id);
			if (student != null)
			{
				_db.Students.Remove(student);
				await _db.SaveChangesAsync();
			}
		}
	}
}
