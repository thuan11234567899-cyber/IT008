using System.Windows;
using DoAn_IT008.Models;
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
				bool isAuthPage = e.Content is INoSidebarPage;

				// Ẩn Sidebar nếu Page có gắn INoSidebarPage (LoginPage, RegisterPage...)
				MainSidebar.Visibility = isAuthPage
					? Visibility.Collapsed
					: Visibility.Visible;

				// Cập nhật tên người dùng & ẩn/hiện menu Admin mỗi khi hiện Sidebar
				if (!isAuthPage)
				{
					MainSidebar.UpdateUserInfo();
				}

				// Đồng bộ lại trạng thái Active trên Sidebar khi vào Trang chủ
				if (e.Content is HomePage)
				{
					MainSidebar.SetActiveMenu("Home");
				}
			};

			// Khởi động vào màn hình Đăng nhập (không có Sidebar)
			MainFrame.Navigate(new HomePage());
		}

		private void MainSidebar_NavigationRequested(object? sender, string routeTag)
		{
			// Chặn điều hướng vào các trang quản trị nếu không phải Admin
			bool isAdminRoute = routeTag is "UserManagement" or "EventManagement";
			if (isAdminRoute && AuthService.CurrentUser?.Role != "Admin")
			{
				MessageBox.Show(
					"Bạn không có quyền truy cập chức năng quản trị.",
					"Từ chối truy cập",
					MessageBoxButton.OK,
					MessageBoxImage.Warning);
				return;
			}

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
					AuthService.Logout();
					MainFrame.Navigate(new LoginPage());

					while (MainFrame.CanGoBack)
					{
						MainFrame.RemoveBackEntry();
					}
					break;
				case "UserInfo":
					MainFrame.Navigate(new MyInfoPage());
					break;
				case "UserTickets":
					MainFrame.Navigate(new MyTicketPage());
					break;
				case "UserManagement":
					MainFrame.Navigate(new UserManagementPage());
					break;
				case "EventManagement":
					MainFrame.Navigate(new EventManagementPage());
					break;
				case "EventDetail":
					MainFrame.Navigate(new EventDetailPage());
					break;
				case "BuyTicket":
					MainFrame.Navigate(new BuyTicketPage());
					break;
				case "AddEditEvent":
					MainFrame.Navigate(new AddEditEventPage());
					break;
				case "EventTicketManagement":
					MainFrame.Navigate(new EventTicketManagementPage());
					break;
			}
		}
	}
}