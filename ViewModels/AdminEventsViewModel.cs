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
		private readonly List<Event> _allEvents;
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

			_allEvents = new List<Event>
			{
				new Event
				{
					EventId = 201,
					EventName = "Đêm Nhạc Acoustic Mùa Đông 2026",
					Location = "Hội trường A - Đại học CNTT (UIT)",
					StartTime = new DateTime(2026, 12, 20, 18, 30, 0),
					EndTime = new DateTime(2026, 12, 20, 22, 0, 0),
					Description = "Chương trình giao lưu âm nhạc Acoustic cuối năm."
				},
				new Event
				{
					EventId = 202,
					EventName = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
					Location = "Sân khấu ngoài trời - Khu đô thị ĐHQG",
					StartTime = new DateTime(2026, 12, 25, 19, 0, 0),
					EndTime = new DateTime(2026, 12, 25, 22, 30, 0),
					Description = "Đêm nhạc kết nối sinh viên toàn ĐHQG TP.HCM."
				},
				new Event
				{
					EventId = 198,
					EventName = "Workshop Lập Trình WPF & MVVM Thực Chiến",
					Location = "Phòng E3.2 - Trường ĐH CNTT",
					StartTime = new DateTime(2026, 11, 15, 8, 0, 0),
					EndTime = new DateTime(2026, 11, 15, 11, 30, 0),
					Description = "Hướng dẫn kiến trúc MVVM cho đồ án IT008."
				},
				new Event
				{
					EventId = 205,
					EventName = "Giải Chạy Bộ Sinh Viên UIT Run 2027",
					Location = "Công viên Hồ Đá - TP. Thủ Đức",
					StartTime = new DateTime(2027, 1, 10, 6, 0, 0),
					EndTime = new DateTime(2027, 1, 10, 10, 0, 0),
					Description = "Giải chạy bộ gây quỹ học bổng sinh viên vượt khó."
				}
			};

			FilteredEvents = new ObservableCollection<Event>(_allEvents);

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
				_allEvents.Remove(ev);
				FilteredEvents.Remove(ev);

				OnPropertyChanged(nameof(TotalEvents));
				OnPropertyChanged(nameof(UpcomingEvents));
				OnPropertyChanged(nameof(EndedEvents));
			}
			catch (Exception ex)
			{
				_dialogService.ShowError($"Không thể xóa sự kiện: {ex.Message}");
			}
		}
	}
}