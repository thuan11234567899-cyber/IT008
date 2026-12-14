using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class RegisterPage : Page, INoSidebarPage
	{
		private readonly RegisterViewModel _viewModel;

		public RegisterPage(INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			_viewModel = new RegisterViewModel(navService, dialogService);
			DataContext = _viewModel;
		}

		private void PwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
		{
			_viewModel.Password = PwdPassword.Password;
		}

		private void PwdConfirm_PasswordChanged(object sender, RoutedEventArgs e)
		{
			_viewModel.ConfirmPassword = PwdConfirm.Password;
		}
	}
}