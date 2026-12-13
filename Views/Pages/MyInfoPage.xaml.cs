using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class MyInfoPage : Page
	{
		private readonly MyInfoViewModel _viewModel;

		public MyInfoPage(INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			_viewModel = new MyInfoViewModel(navService, dialogService);
			_viewModel.ClearPasswordBoxesAction = () =>
			{
				PwdCurrent.Clear();
				PwdNew.Clear();
				PwdConfirm.Clear();
			};
			DataContext = _viewModel;
		}

		private void PwdCurrent_PasswordChanged(object sender, RoutedEventArgs e)
			=> _viewModel.CurrentPassword = PwdCurrent.Password;

		private void PwdNew_PasswordChanged(object sender, RoutedEventArgs e)
			=> _viewModel.NewPassword = PwdNew.Password;

		private void PwdConfirm_PasswordChanged(object sender, RoutedEventArgs e)
			=> _viewModel.ConfirmNewPassword = PwdConfirm.Password;
	}
}