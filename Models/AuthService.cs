using System;
using System.Collections.Generic;
using System.Linq;

namespace DoAn_IT008.Models
{
	public static class AuthService
	{
		// Danh sách tài khoản giả lập trong bộ nhớ
		private static readonly List<UserAccount> _users = new()
		{
			new UserAccount
			{
				Username = "admin",
				Email = "admin@eventticket.vn",
				Password = "123",
				FullName = "Quản trị viên",
				Role = "Admin"
			},
			new UserAccount
			{
				Username = "user",
				Email = "user@gmail.com",
				Password = "123",
				FullName = "Nguyễn Văn A",
				Role = "User"
			}
		};

		// Lưu thông tin tài khoản đang đăng nhập (dùng cho HomePage / Sidebar)
		public static UserAccount? CurrentUser { get; private set; }

		// Lưu tên đăng nhập nếu người dùng tick "Ghi nhớ đăng nhập"
		public static string? RememberedUsername { get; set; }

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

		// Hàm hỗ trợ sẵn cho RegisterPage dùng chung danh sách này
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

			_users.Add(newUser);
			return true;
		}

		public static void Logout()
		{
			CurrentUser = null;
		}
	}
}