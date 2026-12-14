using System;
using System.Collections.Generic;
using System.Linq;
using DoAn_IT008.Models;

namespace Models.Services
{
	public static class AuthService
	{
		private static readonly List<UserAccount> _users = new()
		{
			new UserAccount
			{
				UserId = 1,
				Username = "admin",
				Email = "admin@eventticket.vn",
				Password = "123",
				FullName = "Quản trị viên",
				Phone = "0901 234 567",
				Role = "Admin",
				IsActive = true,
				CreatedAt = new DateTime(2026, 10, 10)
			},
			new UserAccount
			{
				UserId = 2,
				Username = "user",
				Email = "user@gmail.com",
				Password = "123",
				FullName = "Nguyễn Văn A",
				Phone = "0912 345 678",
				Role = "User",
				IsActive = true,
				CreatedAt = new DateTime(2026, 10, 15)
			}
		};

		public static UserAccount? CurrentUser { get; private set; }
		public static string? RememberedUsername { get; set; }

		public static IReadOnlyList<UserAccount> Users => _users;

		public static bool Login(string usernameOrEmail, string password, out string errorMessage)
		{
			errorMessage = string.Empty;

			if (string.IsNullOrWhiteSpace(usernameOrEmail))
			{
				errorMessage = "Vui lòng nhập tên đăng nhập hoặc email.";
				return false;
			}

			if (string.IsNullOrWhiteSpace(password))
			{
				errorMessage = "Vui lòng nhập mật khẩu.";
				return false;
			}

			var account = _users.FirstOrDefault(u =>
				(u.Username.Equals(usernameOrEmail.Trim(), StringComparison.OrdinalIgnoreCase) ||
				 u.Email.Equals(usernameOrEmail.Trim(), StringComparison.OrdinalIgnoreCase)) &&
				u.Password == password);

			if (account == null)
			{
				errorMessage = "Tên đăng nhập/Email hoặc mật khẩu không chính xác.";
				return false;
			}

			CurrentUser = account;
			return true;
		}

		public static bool Register(UserAccount newUser, out string errorMessage)
		{
			errorMessage = string.Empty;

			if (_users.Any(u => u.Username.Equals(newUser.Username.Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				errorMessage = "Tên đăng nhập đã tồn tại.";
				return false;
			}

			if (_users.Any(u => u.Email.Equals(newUser.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
			{
				errorMessage = "Email này đã được sử dụng.";
				return false;
			}

			newUser.UserId = _users.Any() ? _users.Max(u => u.UserId) + 1 : 1;
			_users.Add(newUser);
			return true;
		}

		public static bool RemoveUser(UserAccount user) => _users.Remove(user);

		public static void Logout()
		{
			CurrentUser = null;
		}
	}
}