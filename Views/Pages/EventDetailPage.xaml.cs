using DoAn_IT008.Models;
using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class EventDetailPage : Page
	{
		private readonly EventDetailViewModel _viewModel;
		public EventDetailPage(Event? suKien, INavigationService navService)
		{
			InitializeComponent();
			_viewModel = new EventDetailViewModel(suKien, navService);
			DataContext = _viewModel;

			Loaded += (_, _) => _viewModel.LoadData();
		}
	}
}