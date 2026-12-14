using DoAn_IT008.Models;
using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class BuyTicketPage : Page
	{
		public BuyTicketPage(
			Event? suKien,
			EventTicketType? ticketType,
			INavigationService navService,
			IDialogService dialogService)
		{
			InitializeComponent();
			DataContext = new BuyTicketViewModel(suKien, ticketType, navService, dialogService);
		}
	}
}