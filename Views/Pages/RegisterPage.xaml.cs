using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DoAn_IT008.Models;

namespace DoAn_IT008.Views.Pages
{
	// Kế thừa Page và gắn INoSidebarPage để MainWindow tự động ẩn Sidebar
	public partial class RegisterPage : Page, INoSidebarPage
	{
		public RegisterPage()
		{
			InitializeComponent();
			TxtFullName.Focus();
		}

		private void BtnRegister_Click(object sender, RoutedEventArgs e)
		{
			string fullName = TxtFullName.Text.Trim();
			string username = TxtUsername.Text.Trim();
			string email = TxtEmail.Text.Trim();
			string password = PwdPassword.Password;
			string confirmPassword = PwdConfirm.Password;

			if (!ValidateInput(fullName, username, email, password, confirmPassword, out string validationError))
			{
				ShowError(validationError);
				return;
			}

			var newUser = new UserAccount
			{
				FullName = fullName,
				Username = username,
				Email = email,
				Password = password,
				Role = "User"
			};

			if (AuthService.Register(newUser, out string registerError))
			{
				TxtError.Visibility = Visibility.Collapsed;

				// Điền sẵn tên đăng nhập vừa tạo bên trang Login cho tiện đăng nhập thử
				AuthService.RememberedUsername = username;

				MessageBox.Show(
					"Đăng ký tài khoản thành công! Vui lòng đăng nhập để tiếp tục.",
					"Thành công",
					MessageBoxButton.OK,
					MessageBoxImage.Information);

				NavigationService?.Navigate(new LoginPage());
			}
			else
			{
				ShowError(registerError);
			}
		}

		private bool ValidateInput(string fullName, string username, string email, string password, string confirmPassword, out string errorMessage)
		{
			errorMessage = string.Empty;

			if (string.IsNullOrWhiteSpace(fullName))
			{
				errorMessage = "Vui lòng nhập họ và tên.";
				TxtFullName.Focus();
				return false;
			}

			if (string.IsNullOrWhiteSpace(username))
			{
				errorMessage = "Vui lòng nhập tên đăng nhập.";
				TxtUsername.Focus();
				return false;
			}

			if (username.Contains(' '))
			{
				errorMessage = "Tên đăng nhập không được chứa khoảng trắng.";
				TxtUsername.Focus();
				return false;
			}

			if (string.IsNullOrWhiteSpace(email))
			{
				errorMessage = "Vui lòng nhập địa chỉ email.";
				TxtEmail.Focus();
				return false;
			}

			if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
			{
				errorMessage = "Địa chỉ email không đúng định dạng.";
				TxtEmail.Focus();
				return false;
			}

			if (string.IsNullOrWhiteSpace(password))
			{
				errorMessage = "Vui lòng nhập mật khẩu.";
				PwdPassword.Focus();
				return false;
			}

			if (password.Length < 3)
			{
				errorMessage = "Mật khẩu phải có ít nhất 3 ký tự.";
				PwdPassword.Focus();
				return false;
			}

			if (password != confirmPassword)
			{
				errorMessage = "Mật khẩu nhập lại không khớp.";
				PwdConfirm.Clear();
				PwdConfirm.Focus();
				return false;
			}

			if (ChkAgreeTerms.IsChecked != true)
			{
				errorMessage = "Vui lòng đồng ý với Điều khoản sử dụng và Chính sách bảo mật.";
				return false;
			}

			return true;
		}

		private void Input_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				BtnRegister_Click(sender, e);
			}
		}

		private void ShowError(string message)
		{
			TxtError.Text = message;
			TxtError.Visibility = Visibility.Visible;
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