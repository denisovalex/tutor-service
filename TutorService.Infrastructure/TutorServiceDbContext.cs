using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TutorService.Domain.Entities;

namespace TutorService.Infrastructure
{
	public class TutorServiceDbContext
	: IdentityDbContext<TutorServiceUser, IdentityRole<int>, int>
	{
		public TutorServiceDbContext(DbContextOptions<TutorServiceDbContext> options)
			: base(options) { }

		public DbSet<Student> Students { get; set; }
		public DbSet<PlannedLesson> PlannedLessons { get; set; }
		public DbSet<CompletedLesson> CompletedLessons { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Student>(entity =>
			{
				entity.HasKey(s => s.Id);

				
				entity.HasOne<TutorServiceUser>()
					  .WithMany()
					  .HasForeignKey(s => s.UserId)
					  .OnDelete(DeleteBehavior.Cascade);
			});

			modelBuilder.Entity<PlannedLesson>(entity =>
			{
				entity.HasKey(pl => pl.Id);

				entity.HasOne<TutorServiceUser>()
					  .WithMany()
					  .HasForeignKey(pl => pl.UserId)
					  .OnDelete(DeleteBehavior.Cascade);

				entity.HasOne(pl => pl.Student)
					  .WithMany(s => s.PlannedLessons)
					  .HasForeignKey(pl => pl.StudentId)
					  .OnDelete(DeleteBehavior.Cascade);
			});

			modelBuilder.Entity<CompletedLesson>(entity =>
			{
				entity.HasKey(cl => cl.Id);

				entity.HasOne<TutorServiceUser>()
					  .WithMany()
					  .HasForeignKey(cl => cl.UserId)
					  .OnDelete(DeleteBehavior.Cascade);

				entity.HasOne(cl => cl.Student)
					  .WithMany(s => s.CompletedLessons)
					  .HasForeignKey(cl => cl.StudentId)
					  .OnDelete(DeleteBehavior.Cascade);
			});
		}
	}
}
