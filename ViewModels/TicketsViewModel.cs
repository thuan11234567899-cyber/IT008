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
		private readonly List<VeCuaToiItem> _allTickets = new();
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

		public ObservableCollection<VeCuaToiItem> FilteredTickets { get; } = new();

		public ICommand FilterStatusCommand { get; }
		public ICommand ViewTicketDetailCommand { get; }
		public ICommand CancelTicketCommand { get; }

		public MyTicketsViewModel(IDialogService dialogService, IEnumerable<VeCuaToiItem>? initialTickets = null)
		{
			_dialogService = dialogService;

			FilterStatusCommand = new RelayCommand(param =>
			{
				_currentFilter = param?.ToString() ?? "ALL";
				ApplyFilter();
			});

			ViewTicketDetailCommand = new RelayCommand(param =>
			{
				if (param is not VeCuaToiItem ticket) return;

				_dialogService.ShowInfo(
					$"Mã đặt vé: #ĐV-{ticket.MaDatVe}\n" +
					$"Sự kiện: {ticket.TenSuKien}\n" +
					$"Hạng vé: {ticket.TenHangVe} (x{ticket.SoLuong})\n" +
					$"Thời gian: {ticket.ThoiGianBatDau:HH:mm dd/MM/yyyy}\n" +
					$"Địa điểm: {ticket.DiaDiemToChuc}\n" +
					$"Thanh toán: {ticket.PhuongThucTT}\n" +
					$"Tổng tiền: {ticket.TongTien:N0} đ\n" +
					$"Trạng thái: {ticket.TrangThai}",
					"Chi tiết vé");
			});

			CancelTicketCommand = new RelayCommand(param =>
			{
				if (param is not VeCuaToiItem ticket) return;

				bool confirmed = _dialogService.Confirm(
					$"Xác nhận hủy vé #ĐV-{ticket.MaDatVe} ({ticket.TenSuKien})?",
					"Xác nhận hủy vé");

				if (!confirmed) return;

				ticket.TrangThai = "Đã Hủy";
				ApplyFilter();
			});

			if (initialTickets != null)
				_allTickets.AddRange(initialTickets);
			else
				LoadSampleTickets();

			ApplyFilter();
		}

		private void LoadSampleTickets()
		{
			_allTickets.Clear();
			_allTickets.AddRange(new[]
			{
				new VeCuaToiItem
				{
					MaDatVe = 101,
					TenSuKien = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
					TenHangVe = "Vé VIP (Hàng đầu)",
					SoLuong = 2,
					TongTien = 700000m,
					PhuongThucTT = "Ví điện tử MoMo",
					ThoiGianBatDau = new DateTime(2026, 12, 25, 19, 0, 0),
					DiaDiemToChuc = "Sân khấu ngoài trời - Đại học CNTT, TP. Thủ Đức",
					TrangThai = "Đã Thanh Toán"
				},
				new VeCuaToiItem
				{
					MaDatVe = 102,
					TenSuKien = "Triển lãm công nghệ",
					TenHangVe = "Vé Tiêu Chuẩn",
					SoLuong = 1,
					TongTien = 150000m,
					PhuongThucTT = "Tiền mặt tại quầy",
					ThoiGianBatDau = new DateTime(2026, 12, 28, 9, 0, 0),
					DiaDiemToChuc = "Trung tâm Triển lãm",
					TrangThai = "Chờ Thanh Toán"
				}
			});
		}

		private void ApplyFilter()
		{
			string keyword = SearchKeyword.Trim().ToLowerInvariant();

			var filtered = _allTickets.Where(t =>
			{
				bool matchStatus = _currentFilter switch
				{
					"PAID" => string.Equals(t.TrangThai, "Đã Thanh Toán", StringComparison.OrdinalIgnoreCase),
					"PENDING" => string.Equals(t.TrangThai, "Chờ Thanh Toán", StringComparison.OrdinalIgnoreCase),
					"CANCELLED" => string.Equals(t.TrangThai, "Đã Hủy", StringComparison.OrdinalIgnoreCase),
					_ => true
				};

				if (!matchStatus) return false;
				if (string.IsNullOrEmpty(keyword)) return true;

				return t.MaDatVe.ToString().Contains(keyword)
					|| t.TenSuKien.ToLowerInvariant().Contains(keyword)
					|| t.TenHangVe.ToLowerInvariant().Contains(keyword)
					|| t.DiaDiemToChuc.ToLowerInvariant().Contains(keyword);
			});

			FilteredTickets.Clear();
			foreach (var ticket in filtered)
				FilteredTickets.Add(ticket);
		}
	}
}