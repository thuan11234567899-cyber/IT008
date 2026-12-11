using DoAn_IT008.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DoAn_IT008.Views.Pages
{
	/// <summary>
	/// Interaction logic for EventManagementPage.xaml
	/// </summary>
	public partial class EventManagementPage : Page
	{
		public EventManagementPage()
		{
			InitializeComponent();
			DataContext = new AdminEventsViewModel();
		}
	}
}
