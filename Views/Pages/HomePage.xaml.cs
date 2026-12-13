using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class HomePage : Page
	{
		public HomePage(INavigationService navService)
		{
			InitializeComponent();
			DataContext = new HomeViewModel(navService);
		}
	}
}