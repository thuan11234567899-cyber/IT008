using System;
using System.Windows;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Components
{
	public partial class SidebarControl : UserControl
	{
		// Sự kiện báo ra ngoài khi người dùng bấm một mục menu
		public event EventHandler<string>? NavigationRequested;

		public SidebarControl()
		{
			InitializeComponent();
		}

		private void Nav_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button btn && btn.Tag is string routeTag)
			{
				if (routeTag != "Logout")
				{
					SetActiveMenu(routeTag);
				}
				NavigationRequested?.Invoke(this, routeTag);
			}
		}

		// Tự động cập nhật Style Active cho nút tương ứng với Tag
		public void SetActiveMenu(string routeTag)
		{
			var navButtons = new[]
			{
				BtnNavHome,
				BtnNavMyInfo,
				BtnNavTickets,
				BtnNavAdminUsers,
				BtnNavAdminEvents
			};

			var normalStyle = (Style)FindResource("NavButton");
			var activeStyle = (Style)FindResource("NavButtonActive");

			foreach (var btn in navButtons)
			{
				btn.Style = (btn.Tag?.ToString() == routeTag) ? activeStyle : normalStyle;
			}
		}

		// Hàm tiện ích cập nhật thông tin user và ẩn/hiện cụm Quản trị hệ thống
		public void SetUserContext(string displayName, string initials, bool isAdmin)
		{
			TxtUserName.Text = displayName;
			TxtAvatarInitials.Text = initials;
			AdminSection.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
		}
	}
}