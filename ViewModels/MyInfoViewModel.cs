using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class MyInfoViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;
		private readonly UserAccount _user;

		public Action? ClearPasswordBoxesAction { get; set; }

		private string _fullName = string.Empty;
		public string FullName
		{
			get => _fullName;
			set
			{
				if (SetProperty(ref _fullName, value))
					OnPropertyChanged(nameof(AvatarInitials));
			}
		}
		public string Username { get; private set; } = string.Empty;
		private string _email = string.Empty;
		public string Email
		{
			get => _email;
			set => SetProperty(ref _email, value);
		}

		private string _phoneNumber = string.Empty;
		public string PhoneNumber
		{
			get => _phoneNumber;
			set => SetProperty(ref _phoneNumber, value);
		}

		public string RoleName => _user.Role == "Admin" ? "Quản trị viên" : "Thành viên";
		public int TotalTicketsBought { get; } = 5;
		public int TotalEventsJoined { get; } = 3;

		public string AvatarInitials
		{
			get
			{
				var source = string.IsNullOrWhiteSpace(FullName) ? (Username ?? "US") : FullName;
				var parts = source.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length == 0) return "US";
				if (parts.Length == 1)
					return parts[0].Length >= 2 ? parts[0][..2].ToUpper() : parts[0].ToUpper();
				return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
			}
		}

		private bool _isEditing;
		public bool IsEditing
		{
			get => _isEditing;
			set
			{
				if (SetProperty(ref _isEditing, value))
					OnPropertyChanged(nameof(IsReadOnly));
			}
		}

		public bool IsReadOnly => !IsEditing;

		// Các trường đổi mật khẩu
		public string CurrentPassword { get; set; } = string.Empty;
		public string NewPassword { get; set; } = string.Empty;
		public string ConfirmNewPassword { get; set; } = string.Empty;

		public ICommand GoToMyTicketsCommand { get; }
		public ICommand ToggleEditCommand { get; }
		public ICommand CancelEditCommand { get; }
		public ICommand SaveProfileCommand { get; }
		public ICommand ChangePasswordCommand { get; }

		public MyInfoViewModel(INavigationService navService, IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;

			_user = AuthService.CurrentUser ?? new UserAccount
			{
				UserId = 1,
				Username = "nguyenvanan",
				FullName = "Nguyễn Văn An",
				Email = "an.nguyen@gmail.com",
				Phone = "0901 234 567",
				Password = "123",
				Role = "User"
			};

			LoadFromUser();

			GoToMyTicketsCommand = new RelayCommand(_ => _navService.NavigateTo("UserTickets"));
			ToggleEditCommand = new RelayCommand(_ => IsEditing = !IsEditing);
			CancelEditCommand = new RelayCommand(_ =>
			{
				LoadFromUser();
				IsEditing = false;
			});
			SaveProfileCommand = new RelayCommand(_ => SaveProfile());
			ChangePasswordCommand = new RelayCommand(_ => ChangePassword());
		}

		private void LoadFromUser()
		{
			FullName = _user.FullName ?? string.Empty;
			Email = _user.Email ?? string.Empty;
			PhoneNumber = _user.Phone ?? string.Empty;
			Username = _user.Username ?? string.Empty;
		}

		private void SaveProfile()
		{
			if (string.IsNullOrWhiteSpace(FullName))
			{
				_dialogService.ShowWarning("Họ và tên không được để trống.");
				return;
			}

			_user.FullName = FullName.Trim();
			_user.Email = Email.Trim();
			_user.Phone = PhoneNumber.Trim();
			IsEditing = false;

			_dialogService.ShowInfo("Cập nhật thông tin tài khoản thành công!");
		}

		private void ChangePassword()
		{
			if (string.IsNullOrWhiteSpace(CurrentPassword) ||
				string.IsNullOrWhiteSpace(NewPassword) ||
				string.IsNullOrWhiteSpace(ConfirmNewPassword))
			{
				_dialogService.ShowWarning("Vui lòng nhập đầy đủ các trường mật khẩu.");
				return;
			}

			if (CurrentPassword != _user.Password)
			{
				_dialogService.ShowError("Mật khẩu hiện tại không chính xác.");
				return;
			}

			if (NewPassword.Length < 6)
			{
				_dialogService.ShowWarning("Mật khẩu mới phải có tối thiểu 6 ký tự.");
				return;
			}

			if (NewPassword != ConfirmNewPassword)
			{
				_dialogService.ShowError("Xác nhận mật khẩu mới không khớp.");
				return;
			}

			_user.Password = NewPassword;
			CurrentPassword = NewPassword = ConfirmNewPassword = string.Empty;
			ClearPasswordBoxesAction?.Invoke();

			_dialogService.ShowInfo("Đổi mật khẩu thành công!");
		}
	}
}