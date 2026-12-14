using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class EventDetailViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;

		private Event _event = null!;
		public Event Event
		{
			get => _event;
			set => SetProperty(ref _event, value);
		}

		public ObservableCollection<EventTicketType> TicketTypes { get; set; }

		private EventTicketType? _selectedTicketType;
		public EventTicketType? SelectedTicketType
		{
			get => _selectedTicketType;
			set
			{
				if (SetProperty(ref _selectedTicketType, value))
				{
					((RelayCommand)BuyTicketCommand).RaiseCanExecuteChanged();
				}
			}
		}

		private bool _isAdmin;
		public bool IsAdmin
		{
			get => _isAdmin;
			set => SetProperty(ref _isAdmin, value);
		}

		public ICommand GoBackCommand { get; }
		public ICommand BuyTicketCommand { get; }
		public ICommand ManageTicketsCommand { get; }

		public EventDetailViewModel(Event? suKien, INavigationService navService)
		{
			_navService = navService;
			IsAdmin = AuthService.CurrentUser?.Role == "Admin";

			Event = suKien ?? new Event
			{
				EventId = 202,
				EventName = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
				Location = "Sân khấu ngoài trời - Đại học CNTT, TP. Thủ Đức",
				StartTime = new DateTime(2026, 12, 25, 19, 0, 0),
				EndTime = new DateTime(2026, 12, 25, 22, 30, 0),
				Description = "Đêm nhạc kết nối sinh viên toàn khu đô thị Đại học Quốc gia với sự góp mặt của các CLB âm nhạc và khách mời đặc biệt."
			};

			TicketTypes = new ObservableCollection<EventTicketType>
			{
				new EventTicketType { TicketId = 1, EventId = Event.EventId, TicketTypeName = "Vé Standard", Price = 150000, TotalQuantity = 200, SoldQuantity = 145 },
				new EventTicketType { TicketId = 2, EventId = Event.EventId, TicketTypeName = "Vé VIP (Hàng đầu)", Price = 350000, TotalQuantity = 50, SoldQuantity = 38 },
				new EventTicketType { TicketId = 3, EventId = Event.EventId, TicketTypeName = "Vé Early Bird", Price = 100000, TotalQuantity = 100, SoldQuantity = 100 }
			};

			GoBackCommand = new RelayCommand(_ => _navService.GoBack());

			BuyTicketCommand = new RelayCommand(
				execute: _ =>
				{
					if (SelectedTicketType != null)
						_navService.NavigateTo("BuyTicket", (Event, SelectedTicketType));
				},
				canExecute: _ => SelectedTicketType != null && SelectedTicketType.IsAvailable);

			ManageTicketsCommand = new RelayCommand(_ =>
				_navService.NavigateTo("EventTicketManagement", Event));

			SelectedTicketType = TicketTypes.FirstOrDefault(v => v.IsAvailable);
		}
	}
}