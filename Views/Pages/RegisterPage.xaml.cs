using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DoAn_IT008.Views.Pages
{
	// Kế thừa Page và gắn INoSidebarPage để MainWindow tự động ẩn Sidebar
	public partial class RegisterPage : Page, INoSidebarPage
	{
		public RegisterPage()
		{
			InitializeComponent();
		}

		private void BtnRegister_Click(object sender, RoutedEventArgs e)
		{
			// Xử lý đăng ký xong thì quay về trang Đăng nhập
			NavigationService?.Navigate(new LoginPage());
		}

		private void TxtLogin_Click(object sender, MouseButtonEventArgs e)
		{
			if (NavigationService?.CanGoBack == true)
				NavigationService.GoBack();
			else
				NavigationService?.Navigate(new LoginPage());
		}
	}
}