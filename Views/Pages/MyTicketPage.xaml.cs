using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class MyTicketPage : Page
	{
		private readonly MyTicketsViewModel _viewModel;
		public MyTicketPage(IDialogService dialogService)
		{
			InitializeComponent();
			_viewModel = new MyTicketsViewModel(dialogService);

			DataContext = _viewModel;

			Loaded += (_, _) => _viewModel.LoadData();
		}
	}
}