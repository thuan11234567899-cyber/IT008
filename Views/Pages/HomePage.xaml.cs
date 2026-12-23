using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class HomePage : Page
	{
		private readonly HomeViewModel _viewModel;
		public HomePage(INavigationService navService)
		{
			InitializeComponent();
			_viewModel = new HomeViewModel(navService);
			DataContext = _viewModel;

			Loaded += (_, _) => _viewModel.LoadData();
		}
	}
}