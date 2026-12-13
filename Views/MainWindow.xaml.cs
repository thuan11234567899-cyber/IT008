using DoAn_IT008.Models;
using DoAn_IT008.Views.Pages;
using DoAn_IT008.Views.Services;
using Models.Services;
using System.Windows;

namespace DoAn_IT008.Views
{
	public partial class MainWindow : Window, INavigationService
	{
		private readonly IDialogService _dialogService = new WpfDialogService();

		public MainWindow()
		{
			InitializeComponent();

			MainFrame.Navigated += (s, e) =>
			{
				bool isAuthPage = e.Content is INoSidebarPage;

				MainSidebar.Visibility = isAuthPage
					? Visibility.Collapsed
					: Visibility.Visible;

				if (!isAuthPage)
				{
					MainSidebar.UpdateUserInfo();
				}

				string? activeTag = e.Content switch
				{
					HomePage or EventDetailPage or BuyTicketPage => "Home",
					MyInfoPage => "UserInfo",
					MyTicketPage => "UserTickets",
					UserManagementPage => "UserManagement",
					EventManagementPage or AddEditEventPage or EventTicketManagementPage => "EventManagement",
					_ => null
				};

				if (activeTag != null)
				{
					MainSidebar.SetActiveMenu(activeTag);
				}
			};

			NavigateTo("Login");
		}

		public void NavigateTo(string routeTag, object? parameter = null)
		{
			bool isAdminRoute = routeTag is "UserManagement" or "EventManagement"
											or "AddEditEvent" or "EventTicketManagement";

			if (isAdminRoute && AuthService.CurrentUser?.Role != "Admin")
			{
				_dialogService.ShowWarning(
					"Bạn không có quyền truy cập chức năng quản trị.",
					"Từ chối truy cập");
				return;
			}

			switch (routeTag)
			{
				case "Home":
					MainFrame.Navigate(new HomePage(this));
					break;
				case "Login":
					MainFrame.Navigate(new LoginPage(this, _dialogService));
					break;
				case "Register":
					MainFrame.Navigate(new RegisterPage(this, _dialogService));
					break;
				case "Logout":
					AuthService.Logout();
					MainFrame.Navigate(new LoginPage(this, _dialogService));
					while (MainFrame.CanGoBack)
					{
						MainFrame.RemoveBackEntry();
					}
					break;
				case "UserInfo":
					MainFrame.Navigate(new MyInfoPage(this, _dialogService));
					break;
				case "UserTickets":
					MainFrame.Navigate(new MyTicketPage(_dialogService));
					break;
				case "UserManagement":
					MainFrame.Navigate(new UserManagementPage(_dialogService));
					break;
				case "EventManagement":
					MainFrame.Navigate(new EventManagementPage(this, _dialogService));
					break;
				case "EventDetail":
					MainFrame.Navigate(new EventDetailPage(parameter as SuKien, this));
					break;
				case "BuyTicket":
					var tuple = parameter as (SuKien, LoaiVeSuKien)?;
					MainFrame.Navigate(new BuyTicketPage(tuple?.Item1, tuple?.Item2, this, _dialogService));
					break;
				case "AddEditEvent":
					MainFrame.Navigate(new AddEditEventPage(parameter as SuKien, this, _dialogService));
					break;
				case "EventTicketManagement":
					MainFrame.Navigate(new EventTicketManagementPage(parameter as SuKien, this, _dialogService));
					break;
			}
		}

		public void GoBack()
		{
			if (MainFrame.CanGoBack)
				MainFrame.GoBack();
		}

		private void MainSidebar_NavigationRequested(object? sender, string routeTag)
			=> NavigateTo(routeTag);
	}
}