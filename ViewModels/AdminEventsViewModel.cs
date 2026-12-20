using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class AdminEventsViewModel : BaseViewModel
	{
		private List<Event> _allEvents = new();
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		public ObservableCollection<Event> FilteredEvents { get; set; }

		private string _searchText = string.Empty;
		public string SearchText
		{
			get => _searchText;
			set
			{
				if (SetProperty(ref _searchText, value))
					ApplyFilter();
			}
		}

		public List<string> StatusFilters { get; } = new()
		{
			"Tất cả",
			"Sắp diễn ra",
			"Đã kết thúc"
		};

		private string _selectedStatusFilter = "Tất cả";
		public string SelectedStatusFilter
		{
			get => _selectedStatusFilter;
			set
			{
				if (SetProperty(ref _selectedStatusFilter, value))
					ApplyFilter();
			}
		}

		public int TotalEvents => _allEvents.Count;
		public int UpcomingEvents => _allEvents.Count(e => !e.IsEnded);
		public int EndedEvents => _allEvents.Count(e => e.IsEnded);

		public ICommand AddEventCommand { get; }
		public ICommand ViewDetailCommand { get; }
		public ICommand EditEventCommand { get; }
		public ICommand DeleteEventCommand { get; }

		public AdminEventsViewModel(INavigationService navService, IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;
			FilteredEvents = new ObservableCollection<Event>();

			AddEventCommand = new RelayCommand(_ => _navService.NavigateTo("AddEditEvent", null));

			ViewDetailCommand = new RelayCommand(param =>
			{
				if (param is Event ev)
					_navService.NavigateTo("EventDetail", ev);
			});

			EditEventCommand = new RelayCommand(param =>
			{
				if (param is Event ev)
					_navService.NavigateTo("AddEditEvent", ev);
			});

			DeleteEventCommand = new RelayCommand(param =>
			{
				if (param is Event ev)
					DeleteEvent(ev);
			});

			LoadData();
		}

		// Hiển thị màn hình
		public void LoadData()
		{
			_allEvents = EventService.GetAllEvents();
			ApplyFilter();

			OnPropertyChanged(nameof(TotalEvents));
			OnPropertyChanged(nameof(UpcomingEvents));
			OnPropertyChanged(nameof(EndedEvents));
		}
		private void ApplyFilter()
		{
			string keyword = (SearchText ?? string.Empty).Trim().ToLowerInvariant();

			var result = _allEvents.Where(e =>
			{
				bool matchKeyword = string.IsNullOrEmpty(keyword) ||
					e.EventName.ToLowerInvariant().Contains(keyword) ||
					e.Location.ToLowerInvariant().Contains(keyword) ||
					e.EventId.ToString().Contains(keyword);

				bool matchStatus = SelectedStatusFilter == "Tất cả"
					|| (SelectedStatusFilter == "Sắp diễn ra" && !e.IsEnded)
					|| (SelectedStatusFilter == "Đã kết thúc" && e.IsEnded);

				return matchKeyword && matchStatus;
			});

			FilteredEvents.Clear();
			foreach (var item in result)
				FilteredEvents.Add(item);
		}

		private void DeleteEvent(Event ev)
		{
			bool confirmed = _dialogService.Confirm(
				$"Bạn có chắc muốn xóa sự kiện \"{ev.EventName}\" (#{ev.EventId}) không?\nThao tác này không thể hoàn tác.",
				"Xác nhận xóa");

			if (!confirmed)
				return;

			try
			{
				if(!EventService.DeleteEvent(ev.EventId, out string error))
				{
					_dialogService.ShowWarning(error, "Không thể xóa");
					return;
				}
				LoadData();
			}
			catch (Exception ex)
			{
				_dialogService.ShowError($"Không thể xóa sự kiện: {ex.Message}");
			}
		}
	}
}