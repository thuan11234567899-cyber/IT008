using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class UserRowItem
	{
		public UserAccount Account { get; }
		public string Initials { get; }
		public string FullName => Account.FullName;
		public string Username => $"@{Account.Username}";
		public string Email => Account.Email;
		public string Phone => string.IsNullOrWhiteSpace(Account.Phone) ? "Chưa cập nhật" : Account.Phone;
		public string Role => Account.Role == "Admin" ? "Quản trị viên" : "Khách hàng";
		public string RoleBg => Account.Role == "Admin" ? "#EFF6FF" : "#ECFDF5";
		public string RoleFg => Account.Role == "Admin" ? "#2563EB" : "#006347";
		public string TicketCount { get; }
		public string Status => Account.IsActive ? "Hoạt động" : "Ngoại tuyến";
		public string StatusBg => Account.IsActive ? "#DCFCE7" : "#FEF2F2";
		public string StatusFg => Account.IsActive ? "#15803D" : "#DC2626";
		public string CreatedAt => Account.CreatedAt.ToString("dd/MM/yyyy");

		public UserRowItem(UserAccount account, int ticketCount = 0)
		{
			Account = account;
			TicketCount = $"{ticketCount} vé";
			Initials = BuildInitials(account.FullName, account.Username);
		}

		private static string BuildInitials(string fullName, string username)
		{
			string source = string.IsNullOrWhiteSpace(fullName) ? username : fullName;
			var parts = source.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length >= 2)
				return $"{char.ToUpper(parts[0][0])}{char.ToUpper(parts[^1][0])}";
			if (parts.Length == 1 && parts[0].Length >= 2)
				return parts[0][..2].ToUpper();
			return source.Length > 0 ? char.ToUpper(source[0]).ToString() : "U";
		}
	}

	public class AdminUsersViewModel : BaseViewModel
	{
		private readonly IDialogService _dialogService;
		private readonly List<UserRowItem> _allUsers = new();
		private string _selectedRoleFilter = "ALL";

		public ObservableCollection<UserRowItem> FilteredUsers { get; } = new();

		private string _searchKeyword = string.Empty;
		public string SearchKeyword
		{
			get => _searchKeyword;
			set
			{
				if (SetProperty(ref _searchKeyword, value))
					ApplyFilter();
			}
		}

		public int TotalUsers => _allUsers.Count;
		public int AdminUsers => _allUsers.Count(u => u.Account.Role == "Admin");
		public int CustomerUsers => _allUsers.Count(u => u.Account.Role != "Admin");
		public string AllFilterLabel => $"Tất cả ({TotalUsers})";
		public string PageInfoText => $"Hiển thị {FilteredUsers.Count} trên tổng số {_allUsers.Count} người dùng";

		public ICommand FilterRoleCommand { get; }
		public ICommand ClearSearchCommand { get; }
		public ICommand AddUserCommand { get; }
		public ICommand EditUserCommand { get; }
		public ICommand DeleteUserCommand { get; }

		public AdminUsersViewModel(IDialogService dialogService)
		{
			_dialogService = dialogService;

			LoadUsers();

			FilterRoleCommand = new RelayCommand(param =>
			{
				_selectedRoleFilter = param?.ToString()?.ToUpperInvariant() ?? "ALL";
				ApplyFilter();
			});

			ClearSearchCommand = new RelayCommand(_ => SearchKeyword = string.Empty);
			AddUserCommand = new RelayCommand(_ =>
				_dialogService.ShowInfo("Chức năng mở Dialog thêm người dùng mới.", "Thêm người dùng"));

			EditUserCommand = new RelayCommand(param =>
			{
				if (param is UserRowItem item)
					_dialogService.ShowInfo($"Chỉnh sửa thông tin tài khoản: {item.FullName} ({item.Username})", "Sửa người dùng");
			});

			DeleteUserCommand = new RelayCommand(param =>
			{
				if (param is UserRowItem item)
					DeleteUser(item);
			});
		}

		private void LoadUsers()
		{
			_allUsers.Clear();
			foreach (var acc in AuthService.Users)
			{
				_allUsers.Add(new UserRowItem(acc, acc.Role == "Admin" ? 0 : 5));
			}
			RefreshStats();
			ApplyFilter();
		}

		private void RefreshStats()
		{
			OnPropertyChanged(nameof(TotalUsers));
			OnPropertyChanged(nameof(AdminUsers));
			OnPropertyChanged(nameof(CustomerUsers));
			OnPropertyChanged(nameof(AllFilterLabel));
			OnPropertyChanged(nameof(PageInfoText));
		}

		private void ApplyFilter()
		{
			string keyword = (SearchKeyword ?? string.Empty).Trim().ToLowerInvariant();

			var filtered = _allUsers.Where(u =>
			{
				bool matchRole = _selectedRoleFilter == "ALL"
					|| (_selectedRoleFilter == "ADMIN" && u.Account.Role == "Admin")
					|| (_selectedRoleFilter == "CUSTOMER" && u.Account.Role != "Admin");

				bool matchKeyword = string.IsNullOrEmpty(keyword) ||
					u.FullName.ToLowerInvariant().Contains(keyword) ||
					u.Username.ToLowerInvariant().Contains(keyword) ||
					u.Email.ToLowerInvariant().Contains(keyword) ||
					u.Phone.ToLowerInvariant().Contains(keyword);

				return matchRole && matchKeyword;
			});

			FilteredUsers.Clear();
			foreach (var item in filtered)
				FilteredUsers.Add(item);

			OnPropertyChanged(nameof(PageInfoText));
		}

		private void DeleteUser(UserRowItem item)
		{
			if (AuthService.CurrentUser?.UserId == item.Account.UserId)
			{
				_dialogService.ShowWarning("Bạn không thể xóa tài khoản đang đăng nhập.", "Không thể xóa");
				return;
			}

			bool confirmed = _dialogService.Confirm(
				$"Bạn có chắc muốn xóa tài khoản \"{item.FullName}\" ({item.Username}) không?",
				"Xác nhận xóa người dùng");

			if (!confirmed)
				return;

			AuthService.RemoveUser(item.Account);
			_allUsers.Remove(item);
			FilteredUsers.Remove(item);
			RefreshStats();
		}
	}
}