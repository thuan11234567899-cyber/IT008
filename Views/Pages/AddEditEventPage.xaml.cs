using DoAn_IT008.Models;
using DoAn_IT008.ViewModels;
using Models.Services;
using System.Windows.Controls;

namespace DoAn_IT008.Views.Pages
{
	public partial class AddEditEventPage : Page
	{
		public AddEditEventPage(SuKien? editingEvent, INavigationService navService, IDialogService dialogService)
		{
			InitializeComponent();
			DataContext = new AddEditEventViewModel(editingEvent, navService, dialogService);
		}
	}
}