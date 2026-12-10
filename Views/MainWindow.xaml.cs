using System.Windows;
using DoAn_IT008.Views.Pages;

namespace DoAn_IT008.Views
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();

			MainFrame.Navigated += (s, e) =>
			{
				// Ẩn Sidebar nếu Page có gắn INoSidebarPage (LoginPage, RegisterPage...)
				MainSidebar.Visibility = (e.Content is INoSidebarPage)
					? Visibility.Collapsed
					: Visibility.Visible;

				// Đồng bộ lại trạng thái Active trên Sidebar khi vào Trang chủ
				if (e.Content is HomePage)
				{
					MainSidebar.SetActiveMenu("Home");
				}
			};

			// Khởi động vào màn hình Đăng nhập (không có Sidebar)
			MainFrame.Navigate(new LoginPage());
		}

		private void MainSidebar_NavigationRequested(object? sender, string routeTag)
		{
			// Xử lý điều hướng dựa trên routeTag từ SidebarControl
			switch (routeTag)
			{
				case "Home":
					MainFrame.Navigate(new HomePage());
					break;
				case "Login":
					MainFrame.Navigate(new LoginPage());
					break;
				case "Register":
					MainFrame.Navigate(new RegisterPage());
					break;
				case "Logout":
					MainFrame.Navigate(new LoginPage());
					break;
			}
		}
	}
}