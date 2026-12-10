using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_IT008.Models
{
	public class UserAccount
	{
		string _username = string.Empty;
		string _email = string.Empty;
		string _password = string.Empty;
		string _fullName = string.Empty;
		string _role = string.Empty;

		public string Username { get => _username; set => _username = value; }
		public string Email { get => _email; set => _email = value; }
		public string Password { get => _password; set => _password = value; }
		public string FullName { get => _fullName; set => _fullName = value; }
		public string Role { get => _role; set => _role = value; }
	}
}
