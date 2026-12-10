using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DoAn_IT008.Models;

namespace DoAn_IT008.Views.Components
{
	public partial class SidebarControl : UserControl
	{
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

		public void SetActiveMenu(string routeTag)
		{
			var normalStyle = (Style)FindResource("NavButton");
			var activeStyle = (Style)FindResource("NavButtonActive");

			BtnNavHome.Style = normalStyle;
			BtnNavMyInfo.Style = normalStyle;
			BtnNavTickets.Style = normalStyle;
			BtnNavAdminUsers.Style = normalStyle;
			BtnNavAdminEvents.Style = normalStyle;

			switch (routeTag)
			{
				case "Home":
					BtnNavHome.Style = activeStyle;
					break;
				case "UserInfo":
					BtnNavMyInfo.Style = activeStyle;
					break;
				case "UserTickets":
					BtnNavTickets.Style = activeStyle;
					break;
				case "UserManagement":
					BtnNavAdminUsers.Style = activeStyle;
					break;
				case "EventManagement":
					BtnNavAdminEvents.Style = activeStyle;
					break;
			}
		}

		public void UpdateUserInfo()
		{
			var user = AuthService.CurrentUser;

			if (user != null)
			{
				string displayName = string.IsNullOrWhiteSpace(user.FullName)
					? user.Username
					: user.FullName;

				TxtUserName.Text = displayName;
				TxtAvatarInitials.Text = GetInitials(displayName);

				bool isAdmin = user.Role == "Admin";
				AdminSection.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
			}
			else
			{
				TxtUserName.Text = "Khách";
				TxtAvatarInitials.Text = "KH";
				AdminSection.Visibility = Visibility.Collapsed;
			}
		}

		private static string GetInitials(string name)
		{
			var words = name.Trim()
				.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			if (words.Length >= 2)
			{
				return $"{char.ToUpper(words.First()[0])}{char.ToUpper(words.Last()[0])}";
			}

			if (words.Length == 1 && words[0].Length >= 2)
			{
				return words[0][..2].ToUpper();
			}

			return name.Length > 0 ? char.ToUpper(name[0]).ToString() : "U";
		}
	}
}