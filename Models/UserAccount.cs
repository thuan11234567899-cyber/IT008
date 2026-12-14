using System;

namespace DoAn_IT008.Models
{
	public class UserAccount
	{
		public long UserId { get; set; }
		public string Username { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string FullName { get; set; } = string.Empty;
		public string Phone { get; set; } = string.Empty;
		public DateTime? DateOfBirth { get; set; }
		public string Address { get; set; } = string.Empty;
		public string Role { get; set; } = "User";
		public bool IsActive { get; set; } = true;
		public DateTime CreatedAt { get; set; } = DateTime.Now;
	}
}