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
		private readonly long _eventId;

		private Event _event = null!;
		public Event Event
		{
			get => _event;
			set => SetProperty(ref _event, value);
		}

		public ObservableCollection<EventTicketType> TicketTypes { get; } = new();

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

			Event = suKien ?? EventService.GetAllEvents().FirstOrDefault() ?? new Event();
			_eventId = Event.EventId;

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

			LoadData();
		}

		public void LoadData()
		{
			var latestEvent = EventService.GetEventById(_eventId);
			if (latestEvent != null)
				Event = latestEvent;
			long? previousSelectedId = SelectedTicketType?.TicketId;

			TicketTypes.Clear();
			List<EventTicketType> items = EventService.GetTicketTypesByEvent(_eventId);
			foreach (var item in items)
				TicketTypes.Add(item);

			SelectedTicketType = TicketTypes.FirstOrDefault(v => v.TicketId == previousSelectedId && v.IsAvailable)
				?? TicketTypes.FirstOrDefault(v => v.IsAvailable);
		}
	}
}