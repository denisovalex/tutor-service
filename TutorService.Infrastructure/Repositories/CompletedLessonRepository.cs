using Microsoft.EntityFrameworkCore;
using TutorService.Domain.Entities;
using TutorService.Domain.RepositoryInterfaces;

namespace TutorService.Infrastructure.Repositories
{
	public class CompletedLessonRepository : ICompletedLessonRepository
	{
		private readonly TutorServiceDbContext _db;

		public CompletedLessonRepository(TutorServiceDbContext db)
		{
			_db = db;
		}

		public async Task<CompletedLesson?> GetByIdAsync(int id)
		{
			return await _db.CompletedLessons
				.FirstOrDefaultAsync(cl => cl.Id == id);
		}

		public async Task<IEnumerable<CompletedLesson>> GetByUserIdAsync(int userId)
		{
			return await _db.CompletedLessons
				.Where(cl => cl.UserId == userId)
				.ToListAsync();
		}

		public async Task AddAsync(CompletedLesson lesson)
		{
			await _db.CompletedLessons.AddAsync(lesson);
			await _db.SaveChangesAsync();
		}

		public async Task UpdateAsync(CompletedLesson lesson)
		{
			_db.CompletedLessons.Update(lesson);
			await _db.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var lesson = await _db.CompletedLessons.FindAsync(id);
			if (lesson != null)
			{
				_db.CompletedLessons.Remove(lesson);
				await _db.SaveChangesAsync();
			}
		}
	}
}
