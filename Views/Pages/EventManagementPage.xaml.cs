using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class EventManagementPage : Page
	{
		public EventManagementPage(INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			DataContext = new AdminEventsViewModel(navService, dialogService);
		}
	}
}