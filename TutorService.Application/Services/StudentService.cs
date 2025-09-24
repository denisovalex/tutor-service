using TutorService.Domain.Entities;
using TutorService.Domain.RepositoryInterfaces;

namespace TutorService.Application.Services
{
	public class StudentService
	{
		private readonly IStudentRepository _students;

		public StudentService(IStudentRepository students)
		{
			_students = students;
		}

		public async Task<int> CreateStudentAsync(int userId, string name, bool isActive)
		{
			var student = new Student
			{
				Name = name,
				IsActive = isActive,
				UserId = userId
			};

			await _students.AddAsync(student);
			return student.Id;
		}

		public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync(int userId)
		{
			var students = await _students.GetByUserIdAsync(userId);

			return students.Select(s => new StudentDto(
				s.Id,
				s.Name,
				s.IsActive
			));
		}

		public async Task UpdateStudentAsync(int userId, int studentId, string name, bool isActive)
		{
			var student = await _students.GetByIdAsync(studentId);
			if (student == null || student.UserId != userId)
				throw new InvalidOperationException("Student not found or access denied.");

			student.Name = name;
			student.IsActive = isActive;

			await _students.UpdateAsync(student);
		}

		public async Task DeleteStudentAsync(int userId, int studentId)
		{
			var student = await _students.GetByIdAsync(studentId);
			if (student == null || student.UserId != userId)
				throw new UnauthorizedAccessException("Student not found or access denied.");

			await _students.DeleteAsync(studentId);
		}
	}

	public record StudentDto(int Id, string Name, bool IsActive);
}
