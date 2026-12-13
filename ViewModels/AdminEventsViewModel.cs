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
		private readonly List<SuKien> _allEvents;
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		public ObservableCollection<SuKien> FilteredEvents { get; set; }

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

			_allEvents = new List<SuKien>
			{
				new SuKien
				{
					MaSuKien = 201,
					TenSuKien = "Đêm Nhạc Acoustic Mùa Đông 2026",
					DiaDiemToChuc = "Hội trường A - Đại học CNTT (UIT)",
					ThoiGianBatDau = new DateTime(2026, 12, 20, 18, 30, 0),
					ThoiGianKetThuc = new DateTime(2026, 12, 20, 22, 0, 0),
					MoTa = "Chương trình giao lưu âm nhạc Acoustic cuối năm."
				},
				new SuKien
				{
					MaSuKien = 202,
					TenSuKien = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
					DiaDiemToChuc = "Sân khấu ngoài trời - Khu đô thị ĐHQG",
					ThoiGianBatDau = new DateTime(2026, 12, 25, 19, 0, 0),
					ThoiGianKetThuc = new DateTime(2026, 12, 25, 22, 30, 0),
					MoTa = "Đêm nhạc kết nối sinh viên toàn ĐHQG TP.HCM."
				},
				new SuKien
				{
					MaSuKien = 198,
					TenSuKien = "Workshop Lập Trình WPF & MVVM Thực Chiến",
					DiaDiemToChuc = "Phòng E3.2 - Trường ĐH CNTT",
					ThoiGianBatDau = new DateTime(2026, 11, 15, 8, 0, 0),
					ThoiGianKetThuc = new DateTime(2026, 11, 15, 11, 30, 0),
					MoTa = "Hướng dẫn kiến trúc MVVM cho đồ án IT008."
				},
				new SuKien
				{
					MaSuKien = 205,
					TenSuKien = "Giải Chạy Bộ Sinh Viên UIT Run 2027",
					DiaDiemToChuc = "Công viên Hồ Đá - TP. Thủ Đức",
					ThoiGianBatDau = new DateTime(2027, 1, 10, 6, 0, 0),
					ThoiGianKetThuc = new DateTime(2027, 1, 10, 10, 0, 0),
					MoTa = "Giải chạy bộ gây quỹ học bổng sinh viên vượt khó."
				}
			};

			FilteredEvents = new ObservableCollection<SuKien>(_allEvents);

			AddEventCommand = new RelayCommand(_ => _navService.NavigateTo("AddEditEvent", null));

			ViewDetailCommand = new RelayCommand(param =>
			{
				if (param is SuKien ev)
					_navService.NavigateTo("EventDetail", ev);
			});

			EditEventCommand = new RelayCommand(param =>
			{
				if (param is SuKien ev)
					_navService.NavigateTo("AddEditEvent", ev);
			});

			DeleteEventCommand = new RelayCommand(param =>
			{
				if (param is SuKien ev)
					DeleteEvent(ev);
			});
		}

		private void ApplyFilter()
		{
			string keyword = (SearchText ?? string.Empty).Trim().ToLowerInvariant();

			var result = _allEvents.Where(e =>
			{
				bool matchKeyword = string.IsNullOrEmpty(keyword) ||
					e.TenSuKien.ToLowerInvariant().Contains(keyword) ||
					e.DiaDiemToChuc.ToLowerInvariant().Contains(keyword) ||
					e.MaSuKien.ToString().Contains(keyword);

				bool matchStatus = SelectedStatusFilter == "Tất cả"
					|| (SelectedStatusFilter == "Sắp diễn ra" && !e.IsEnded)
					|| (SelectedStatusFilter == "Đã kết thúc" && e.IsEnded);

				return matchKeyword && matchStatus;
			});

			FilteredEvents.Clear();
			foreach (var item in result)
				FilteredEvents.Add(item);
		}

		private void DeleteEvent(SuKien ev)
		{
			bool confirmed = _dialogService.Confirm(
				$"Bạn có chắc muốn xóa sự kiện \"{ev.TenSuKien}\" (#{ev.MaSuKien}) không?\nThao tác này không thể hoàn tác.",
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