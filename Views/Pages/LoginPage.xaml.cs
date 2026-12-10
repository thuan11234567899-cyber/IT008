using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DoAn_IT008.Views.Pages
{
	// Kế thừa Page và gắn INoSidebarPage để MainWindow tự động ẩn Sidebar
	public partial class LoginPage : Page, INoSidebarPage
	{
		public LoginPage()
		{
			InitializeComponent();
		}

		private void BtnLogin_Click(object sender, RoutedEventArgs e)
		{
			// Kiểm tra tài khoản xong thì chuyển sang Trang chủ (Sidebar tự hiện lại)
			NavigationService?.Navigate(new HomePage());
		}

		private void TxtRegister_Click(object sender, MouseButtonEventArgs e)
		{
			NavigationService?.Navigate(new RegisterPage());
		}
	}
}