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

		private SuKien _event = null!;
		public SuKien Event
		{
			get => _event;
			set => SetProperty(ref _event, value);
		}

		public ObservableCollection<LoaiVeSuKien> TicketTypes { get; set; }

		private LoaiVeSuKien? _selectedTicketType;
		public LoaiVeSuKien? SelectedTicketType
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

		public EventDetailViewModel(SuKien? suKien, INavigationService navService)
		{
			_navService = navService;
			IsAdmin = AuthService.CurrentUser?.Role == "Admin";

			Event = suKien ?? new SuKien
			{
				MaSuKien = 202,
				TenSuKien = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
				DiaDiemToChuc = "Sân khấu ngoài trời - Đại học CNTT, TP. Thủ Đức",
				ThoiGianBatDau = new DateTime(2026, 12, 25, 19, 0, 0),
				ThoiGianKetThuc = new DateTime(2026, 12, 25, 22, 30, 0),
				MoTa = "Đêm nhạc kết nối sinh viên toàn khu đô thị Đại học Quốc gia với sự góp mặt của các CLB âm nhạc và khách mời đặc biệt."
			};

			TicketTypes = new ObservableCollection<LoaiVeSuKien>
			{
				new LoaiVeSuKien { MaVe = 1, MaSuKien = Event.MaSuKien, TenHangVe = "Vé Standard", GiaVe = 150000, TongSoLuong = 200, SoLuongDaBan = 145 },
				new LoaiVeSuKien { MaVe = 2, MaSuKien = Event.MaSuKien, TenHangVe = "Vé VIP (Hàng đầu)", GiaVe = 350000, TongSoLuong = 50, SoLuongDaBan = 38 },
				new LoaiVeSuKien { MaVe = 3, MaSuKien = Event.MaSuKien, TenHangVe = "Vé Early Bird", GiaVe = 100000, TongSoLuong = 100, SoLuongDaBan = 100 }
			};

			GoBackCommand = new RelayCommand(_ => _navService.GoBack());

			BuyTicketCommand = new RelayCommand(
				execute: _ =>
				{
					if (SelectedTicketType != null)
						_navService.NavigateTo("BuyTicket", (Event, SelectedTicketType));
				},
				canExecute: _ => SelectedTicketType != null && SelectedTicketType.ConVe);

			ManageTicketsCommand = new RelayCommand(_ =>
				_navService.NavigateTo("EventTicketManagement", Event));

			SelectedTicketType = TicketTypes.FirstOrDefault(v => v.ConVe);
		}
	}
}