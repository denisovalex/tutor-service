using Microsoft.AspNetCore.Identity;

namespace TutorService.Infrastructure
{
	public class TutorServiceUser : IdentityUser<int>
	{
		public string FullName { get; set; } = string.Empty;
	}
}
