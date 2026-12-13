using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class UserManagementPage : Page
	{
		public UserManagementPage(IDialogService dialogService)
		{
			InitializeComponent();
			DataContext = new AdminUsersViewModel(dialogService);
		}
	}
}