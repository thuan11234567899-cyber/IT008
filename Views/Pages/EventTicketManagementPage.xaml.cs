using DoAn_IT008.Models;
using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class EventTicketManagementPage : Page
	{
		public EventTicketManagementPage(SuKien? suKien, INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			DataContext = new AdminEventTicketsViewModel(suKien, navService, dialogService);
		}
	}
}