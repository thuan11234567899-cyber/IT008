using DoAn_IT008.Models;
using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class EventDetailPage : Page
	{
		public EventDetailPage(SuKien? suKien, INavigationService navService)
		{
			InitializeComponent();
			DataContext = new EventDetailViewModel(suKien, navService);
		}
	}
}