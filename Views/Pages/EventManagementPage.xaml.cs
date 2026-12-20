using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class EventManagementPage : Page
	{
		private readonly AdminEventsViewModel _viewModel;
		public EventManagementPage(INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			_viewModel = new AdminEventsViewModel(navService, dialogService);
			DataContext = _viewModel;


			// Load lại bảng
			Loaded += (_, _) => _viewModel.LoadData();
		}
	}
}