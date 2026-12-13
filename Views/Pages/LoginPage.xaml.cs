using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class LoginPage : Page, INoSidebarPage
	{
		private readonly LoginViewModel _viewModel;

		public LoginPage(INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			_viewModel = new LoginViewModel(navService, dialogService);
			_viewModel.ClearPasswordBoxAction = () =>
			{
				PwdPassword.Clear();
				PwdPassword.Focus();
			};
			DataContext = _viewModel;
		}

		private void PwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
		{
			_viewModel.Password = PwdPassword.Password;
		}
	}
}