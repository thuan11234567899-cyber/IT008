using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class MyTicketsViewModel : BaseViewModel
	{
		private readonly IDialogService _dialogService;
		private readonly List<MyTicketItem> _allTickets = new();
		private string _currentFilter = "ALL";

		private string _searchKeyword = string.Empty;
		public string SearchKeyword
		{
			get => _searchKeyword;
			set
			{
				if (SetProperty(ref _searchKeyword, value))
					ApplyFilter();
			}
		}

		public ObservableCollection<MyTicketItem> FilteredTickets { get; } = new();

		public ICommand FilterStatusCommand { get; }
		public ICommand ViewTicketDetailCommand { get; }
		public ICommand CancelTicketCommand { get; }

		public MyTicketsViewModel(IDialogService dialogService, IEnumerable<MyTicketItem>? initialTickets = null)
		{
			_dialogService = dialogService;

			FilterStatusCommand = new RelayCommand(param =>
			{
				_currentFilter = param?.ToString() ?? "ALL";
				ApplyFilter();
			});

			ViewTicketDetailCommand = new RelayCommand(param =>
			{
				if (param is not MyTicketItem ticket) return;

				_dialogService.ShowInfo(
					$"Mã đặt vé: #ĐV-{ticket.BookingId}\n" +
					$"Sự kiện: {ticket.EventName}\n" +
					$"Hạng vé: {ticket.TicketTypeName} (x{ticket.Quantity})\n" +
					$"Thời gian: {ticket.StartTime:HH:mm dd/MM/yyyy}\n" +
					$"Địa điểm: {ticket.Location}\n" +
					$"Thanh toán: {ticket.PaymentMethod}\n" +
					$"Tổng tiền: {ticket.TotalAmount:N0} đ\n" +
					$"Trạng thái: {ticket.Status}",
					"Chi tiết vé");
			});

			CancelTicketCommand = new RelayCommand(param =>
			{
				if (param is not MyTicketItem ticket) return;

				bool confirmed = _dialogService.Confirm(
					$"Xác nhận hủy vé #ĐV-{ticket.BookingId} ({ticket.EventName})?",
					"Xác nhận hủy vé");

				if (!confirmed) return;

				if(!BookingService.CancelBooking(ticket.BookingId, out string error))
				{
					_dialogService.ShowWarning(error, "Không thể hủy vé");
					return;
				}

				_dialogService.ShowInfo("Đã hủy vé thành công!", "Thành công");
				LoadData();
			});

			if (initialTickets != null)
			{
				_allTickets.AddRange(initialTickets);
				ApplyFilter();
			}
			else
				LoadData();
		}


		public void LoadData()
		{
			long currentUserId = AuthService.CurrentUser?.UserId ?? 0;
			_allTickets.Clear();
			_allTickets.AddRange(BookingService.GetTicketsByUser(currentUserId));

			ApplyFilter();
		}
		private void ApplyFilter()
		{
			string keyword = SearchKeyword.Trim().ToLowerInvariant();

			var filtered = _allTickets.Where(t =>
			{
				bool matchStatus = _currentFilter switch
				{
					"PAID" => string.Equals(t.Status, "Đã Thanh Toán", StringComparison.OrdinalIgnoreCase),
					"PENDING" => string.Equals(t.Status, "Chờ Thanh Toán", StringComparison.OrdinalIgnoreCase),
					"CANCELLED" => string.Equals(t.Status, "Đã Hủy", StringComparison.OrdinalIgnoreCase),
					_ => true
				};

				if (!matchStatus) return false;
				if (string.IsNullOrEmpty(keyword)) return true;

				return t.BookingId.ToString().Contains(keyword)
					|| t.EventName.ToLowerInvariant().Contains(keyword)
					|| t.TicketTypeName.ToLowerInvariant().Contains(keyword)
					|| t.Location.ToLowerInvariant().Contains(keyword);
			});

			FilteredTickets.Clear();
			foreach (var ticket in filtered)
				FilteredTickets.Add(ticket);
		}
	}
}