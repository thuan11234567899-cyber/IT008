using Models.Services;
using System.Windows;

namespace DoAn_IT008.Views.Services
{
	public class WpfDialogService : IDialogService
	{
		public void ShowInfo(string message, string title = "Thông báo")
			=> MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

		public void ShowWarning(string message, string title = "Cảnh báo")
			=> MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);

		public void ShowError(string message, string title = "Lỗi")
			=> MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

		public bool Confirm(string message, string title = "Xác nhận")
			=> MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
	}
}