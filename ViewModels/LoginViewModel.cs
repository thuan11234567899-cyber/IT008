using Models.Services;
using System;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class LoginViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		public Action? ClearPasswordBoxAction { get; set; }

		private string _usernameOrEmail = string.Empty;
		public string UsernameOrEmail
		{
			get => _usernameOrEmail;
			set { SetProperty(ref _usernameOrEmail, value); ClearError(); }
		}

		private string _password = string.Empty;
		public string Password
		{
			get => _password;
			set { SetProperty(ref _password, value); ClearError(); }
		}

		private bool _rememberMe;
		public bool RememberMe
		{
			get => _rememberMe;
			set => SetProperty(ref _rememberMe, value);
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

		public ICommand LoginCommand { get; }
		public ICommand ForgotPasswordCommand { get; }
		public ICommand NavigateToRegisterCommand { get; }

		public LoginViewModel(INavigationService navService, IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;

			if (!string.IsNullOrEmpty(AuthService.RememberedUsername))
			{
				UsernameOrEmail = AuthService.RememberedUsername;
				RememberMe = true;
			}

			LoginCommand = new RelayCommand(_ => ExecuteLogin());
			ForgotPasswordCommand = new RelayCommand(_ =>
			{
				_dialogService.ShowInfo(
					"Tính năng khôi phục mật khẩu đang phát triển.\n\n" +
					"Tài khoản dùng thử:\n" +
					"• Admin: admin / 123\n" +
					"• User: user / 123",
					"Quên mật khẩu");
			});
			NavigateToRegisterCommand = new RelayCommand(_ => _navService.NavigateTo("Register"));
		}

		private void ClearError()
		{
			if (HasError) ErrorMessage = string.Empty;
		}

		private void ExecuteLogin()
		{
			if (AuthService.Login(UsernameOrEmail, Password, out string error))
			{
				ErrorMessage = string.Empty;
				AuthService.RememberedUsername = RememberMe ? UsernameOrEmail.Trim() : null;
				_navService.NavigateTo("Home");
			}
			else
			{
				ErrorMessage = error;
				Password = string.Empty;
				ClearPasswordBoxAction?.Invoke();
			}
		}
	}
}