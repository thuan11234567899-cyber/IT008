using DoAn_IT008.Models;
using Models.Services;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class RegisterViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		private string _fullName = string.Empty;
		public string FullName
		{
			get => _fullName;
			set { SetProperty(ref _fullName, value); ClearError(); }
		}

		private string _username = string.Empty;
		public string Username
		{
			get => _username;
			set { SetProperty(ref _username, value); ClearError(); }
		}

		private string _email = string.Empty;
		public string Email
		{
			get => _email;
			set { SetProperty(ref _email, value); ClearError(); }
		}

		private string _password = string.Empty;
		public string Password
		{
			get => _password;
			set { SetProperty(ref _password, value); ClearError(); }
		}

		private string _confirmPassword = string.Empty;
		public string ConfirmPassword
		{
			get => _confirmPassword;
			set { SetProperty(ref _confirmPassword, value); ClearError(); }
		}

		private bool _agreeTerms;
		public bool AgreeTerms
		{
			get => _agreeTerms;
			set { SetProperty(ref _agreeTerms, value); ClearError(); }
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage
		{
			get => _errorMessage;
			set
			{
				if (SetProperty(ref _errorMessage, value))
					OnPropertyChanged(nameof(HasError));
			}
		}

		public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

		public ICommand RegisterCommand { get; }
		public ICommand NavigateToLoginCommand { get; }

		public RegisterViewModel(INavigationService navService, IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;

			RegisterCommand = new RelayCommand(_ => ExecuteRegister());
			NavigateToLoginCommand = new RelayCommand(_ => _navService.NavigateTo("Login"));
		}

		private void ClearError()
		{
			if (HasError) ErrorMessage = string.Empty;
		}

		private void ExecuteRegister()
		{
			string fullName = FullName.Trim();
			string username = Username.Trim();
			string email = Email.Trim();

			if (!ValidateInput(fullName, username, email, out string validationError))
			{
				ErrorMessage = validationError;
				return;
			}

			var newUser = new UserAccount
			{
				FullName = fullName,
				Username = username,
				Email = email,
				Password = Password,
				Role = "User"
			};

			if (AuthService.Register(newUser, out string registerError))
			{
				ErrorMessage = string.Empty;
				AuthService.RememberedUsername = username;

				_dialogService.ShowInfo(
					"Đăng ký tài khoản thành công! Vui lòng đăng nhập để tiếp tục.",
					"Thành công");

				_navService.NavigateTo("Login");
			}
			else
			{
				ErrorMessage = registerError;
			}
		}

		private bool ValidateInput(string fullName, string username, string email, out string errorMessage)
		{
			errorMessage = string.Empty;

			if (string.IsNullOrWhiteSpace(fullName))
			{
				errorMessage = "Vui lòng nhập họ và tên.";
				return false;
			}
			if (string.IsNullOrWhiteSpace(username))
			{
				errorMessage = "Vui lòng nhập tên đăng nhập.";
				return false;
			}
			if (username.Contains(' '))
			{
				errorMessage = "Tên đăng nhập không được chứa khoảng trắng.";
				return false;
			}
			if (string.IsNullOrWhiteSpace(email))
			{
				errorMessage = "Vui lòng nhập địa chỉ email.";
				return false;
			}
			if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
			{
				errorMessage = "Địa chỉ email không đúng định dạng.";
				return false;
			}
			if (string.IsNullOrWhiteSpace(Password))
			{
				errorMessage = "Vui lòng nhập mật khẩu.";
				return false;
			}
			if (Password.Length < 3)
			{
				errorMessage = "Mật khẩu phải có ít nhất 3 ký tự.";
				return false;
			}
			if (Password != ConfirmPassword)
			{
				errorMessage = "Mật khẩu nhập lại không khớp.";
				return false;
			}
			if (!AgreeTerms)
			{
				errorMessage = "Vui lòng đồng ý với Điều khoản sử dụng và Chính sách bảo mật.";
				return false;
			}

			return true;
		}
	}
}