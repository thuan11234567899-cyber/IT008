using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class AddEditEventViewModel : BaseViewModel
	{
		private readonly Event? _editingEvent;
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		public string PageTitle => _editingEvent == null
			? "Thêm sự kiện mới"
			: $"Chỉnh sửa sự kiện #{_editingEvent.EventId}";

		public string SaveButtonText => _editingEvent == null
			? "Tạo sự kiện"
			: "Lưu thay đổi";

		public List<string> Hours { get; } = Enumerable.Range(0, 24).Select(h => h.ToString("00")).ToList();
		public List<string> Minutes { get; } = Enumerable.Range(0, 12).Select(i => (i * 5).ToString("00")).ToList();

		private string _eventName = string.Empty;
		public string EventName
		{
			get => _eventName;
			set { SetProperty(ref _eventName, value); ClearError(); }
		}

		private string _location = string.Empty;
		public string Location
		{
			get => _location;
			set { SetProperty(ref _location, value); ClearError(); }
		}

		private string _description = string.Empty;
		public string Description
		{
			get => _description;
			set => SetProperty(ref _description, value);
		}

		private DateTime? _startDate;
		public DateTime? StartDate
		{
			get => _startDate;
			set { SetProperty(ref _startDate, value); ClearError(); }
		}

		private string _startHour = "18";
		public string StartHour
		{
			get => _startHour;
			set { SetProperty(ref _startHour, value); ClearError(); }
		}

		private string _startMinute = "00";
		public string StartMinute
		{
			get => _startMinute;
			set { SetProperty(ref _startMinute, value); ClearError(); }
		}

		private DateTime? _endDate;
		public DateTime? EndDate
		{
			get => _endDate;
			set { SetProperty(ref _endDate, value); ClearError(); }
		}

		private string _endHour = "21";
		public string EndHour
		{
			get => _endHour;
			set { SetProperty(ref _endHour, value); ClearError(); }
		}

		private string _endMinute = "00";
		public string EndMinute
		{
			get => _endMinute;
			set { SetProperty(ref _endMinute, value); ClearError(); }
		}

		private string _errorMessage = string.Empty;
		public string ErrorMessage
		{
			get => _errorMessage;
			set
			{
				if (SetProperty(ref _errorMessage, value))
					OnPropertyChanged(nameof(HasError));
			}
		}

		public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

		public ICommand SaveCommand { get; }
		public ICommand CancelCommand { get; }

		public AddEditEventViewModel(
			Event? editingEvent,
			INavigationService navService,
			IDialogService dialogService)
		{
			_editingEvent = editingEvent;
			_navService = navService;
			_dialogService = dialogService;

			if (_editingEvent != null)
			{
				EventName = _editingEvent.EventName;
				Location = _editingEvent.Location;
				Description = _editingEvent.Description;

				StartDate = _editingEvent.StartTime.Date;
				StartHour = _editingEvent.StartTime.Hour.ToString("00");
				StartMinute = ((_editingEvent.StartTime.Minute / 5) * 5).ToString("00");

				EndDate = _editingEvent.EndTime.Date;
				EndHour = _editingEvent.EndTime.Hour.ToString("00");
				EndMinute = ((_editingEvent.EndTime.Minute / 5) * 5).ToString("00");
			}
			else
			{
				StartDate = DateTime.Today.AddDays(1);
				EndDate = DateTime.Today.AddDays(1);
			}

			SaveCommand = new RelayCommand(_ => SaveEvent());
			CancelCommand = new RelayCommand(_ => _navService.GoBack());
		}

		private void ClearError()
		{
			if (HasError) ErrorMessage = string.Empty;
		}

		private void SaveEvent()
		{
			if (string.IsNullOrWhiteSpace(EventName))
			{
				ErrorMessage = "Vui lòng nhập tên sự kiện.";
				return;
			}
			if (EventName.Trim().Length > 100)
			{
				ErrorMessage = "Tên sự kiện không được vượt quá 100 ký tự.";
				return;
			}
			if (string.IsNullOrWhiteSpace(Location))
			{
				ErrorMessage = "Vui lòng nhập địa điểm tổ chức.";
				return;
			}
			if (StartDate == null || EndDate == null)
			{
				ErrorMessage = "Vui lòng chọn đầy đủ ngày bắt đầu và ngày kết thúc.";
				return;
			}

			DateTime startTime = StartDate.Value.Date
				.AddHours(int.Parse(StartHour))
				.AddMinutes(int.Parse(StartMinute));

			DateTime endTime = EndDate.Value.Date
				.AddHours(int.Parse(EndHour))
				.AddMinutes(int.Parse(EndMinute));

			if (endTime <= startTime)
			{
				ErrorMessage = "Thời gian kết thúc phải diễn ra sau thời gian bắt đầu.";
				return;
			}

			try
			{
				var savedEvent = _editingEvent ?? new Event();
				savedEvent.EventName = EventName.Trim();
				savedEvent.Location = Location.Trim();
				savedEvent.StartTime = startTime;
				savedEvent.EndTime = endTime;
				savedEvent.Description = (Description ?? string.Empty).Trim();

				if(_editingEvent == null)
				{
					EventService.AddEvent(savedEvent);
				}
				else 
				{
					EventService.UpdateEvent(savedEvent);
				}

				string actionText = _editingEvent == null ? "Thêm sự kiện mới" : "Cập nhật sự kiện";

				_dialogService.ShowInfo(
					$"{actionText} thành công!\n" +
					$"- Tên: {savedEvent.EventName}\n" +
					$"- Địa điểm: {savedEvent.Location}\n" +
					$"- Thời gian: {savedEvent.StartTime:HH:mm dd/MM/yyyy} → {savedEvent.EndTime:HH:mm dd/MM/yyyy}",
					"Thành công");

				_navService.GoBack();
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Có lỗi xảy ra khi lưu sự kiện: {ex.Message}";
			}
		}
	}
}