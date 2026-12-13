using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class MyTicketPage : Page
	{
		public MyTicketPage(IDialogService dialogService)
		{
			InitializeComponent();
			DataContext = new MyTicketsViewModel(dialogService);
		}
	}
}