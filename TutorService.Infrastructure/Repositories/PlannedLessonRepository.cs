using Microsoft.EntityFrameworkCore;
using TutorService.Domain.Entities;
using TutorService.Domain.RepositoryInterfaces;

namespace TutorService.Infrastructure.Repositories
{
	public class PlannedLessonRepository : IPlannedLessonRepository
	{
		private readonly TutorServiceDbContext _db;

		public PlannedLessonRepository(TutorServiceDbContext db)
		{
			_db = db;
		}

		public async Task AddAsync(PlannedLesson lesson)
		{
			await _db.PlannedLessons.AddAsync(lesson);
			await _db.SaveChangesAsync();
		}

		public async Task<PlannedLesson?> GetByIdAsync(int id)
		{
			return await _db.PlannedLessons
				.FirstOrDefaultAsync(pl => pl.Id == id);
		}

		public async Task<IEnumerable<PlannedLesson>> GetByUserIdAsync(int userId)
		{
			return await _db.PlannedLessons
				.Where(pl => pl.UserId == userId)
				.ToListAsync();
		}

		public async Task UpdateAsync(PlannedLesson lesson)
		{
			_db.PlannedLessons.Update(lesson);
			await _db.SaveChangesAsync();
		}

		public async Task DeleteAsync(int id)
		{
			var lesson = await _db.PlannedLessons.FindAsync(id);
			if (lesson != null)
			{
				_db.PlannedLessons.Remove(lesson);
				await _db.SaveChangesAsync();
			}
		}
	}
}
