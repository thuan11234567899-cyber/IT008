using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DoAn_IT008.Models;

namespace DoAn_IT008.Views.Pages
{
	public partial class LoginPage : Page, INoSidebarPage
	{
		public LoginPage()
		{
			InitializeComponent();

			// Tự động điền lại tài khoản nếu trước đó đã chọn "Ghi nhớ đăng nhập"
			if (!string.IsNullOrEmpty(AuthService.RememberedUsername))
			{
				TxtUsername.Text = AuthService.RememberedUsername;
				ChkRememberMe.IsChecked = true;
				PwdPassword.Focus();
			}
			else
			{
				TxtUsername.Focus();
			}
		}

		private void BtnLogin_Click(object sender, RoutedEventArgs e)
		{
			string usernameOrEmail = TxtUsername.Text;
			string password = PwdPassword.Password;

			if (AuthService.Login(usernameOrEmail, password, out string errorMessage))
			{
				TxtError.Visibility = Visibility.Collapsed;

				// Xử lý ghi nhớ đăng nhập
				if (ChkRememberMe.IsChecked == true)
				{
					AuthService.RememberedUsername = usernameOrEmail.Trim();
				}
				else
				{
					AuthService.RememberedUsername = null;
				}

				// Chuyển sang Trang chủ (Sidebar tự hiện lại)
				NavigationService?.Navigate(new HomePage());
			}
			else
			{
				ShowError(errorMessage);
				PwdPassword.Clear();
				PwdPassword.Focus();
			}
		}

		private void Input_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				BtnLogin_Click(sender, e);
			}
		}

		private void TxtForgotPassword_Click(object sender, MouseButtonEventArgs e)
		{
			MessageBox.Show(
				"Tính năng khôi phục mật khẩu đang phát triển.\n\n" +
				"Tài khoản dùng thử:\n" +
				"• Admin: admin / 123\n" +
				"• User: user / 123",
				"Quên mật khẩu",
				MessageBoxButton.OK,
				MessageBoxImage.Information);
		}

		private void TxtRegister_Click(object sender, MouseButtonEventArgs e)
		{
			NavigationService?.Navigate(new RegisterPage());
		}

		private void ShowError(string message)
		{
			TxtError.Text = message;
			TxtError.Visibility = Visibility.Visible;
		}
	}
}