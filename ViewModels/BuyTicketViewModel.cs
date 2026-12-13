using DoAn_IT008.Models;
using Models.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
	public class PaymentMethodOption
	{
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Icon { get; set; } = string.Empty;
	}

	public class BuyTicketViewModel : BaseViewModel
	{
		private readonly INavigationService _navService;
		private readonly IDialogService _dialogService;

		public SuKien Event { get; set; }
		public LoaiVeSuKien TicketType { get; set; }

		private int _quantity = 1;
		public int Quantity
		{
			get => _quantity;
			set
			{
				if (SetProperty(ref _quantity, value))
				{
					OnPropertyChanged(nameof(TongTien));
					((RelayCommand)DecreaseQuantityCommand).RaiseCanExecuteChanged();
					((RelayCommand)IncreaseQuantityCommand).RaiseCanExecuteChanged();
					((RelayCommand)ConfirmPurchaseCommand).RaiseCanExecuteChanged();
				}
			}
		}

		public decimal TongTien => TicketType != null ? Quantity * TicketType.GiaVe : 0;

		public ObservableCollection<PaymentMethodOption> PaymentMethods { get; set; }

		private PaymentMethodOption _selectedPaymentMethod;
		public PaymentMethodOption SelectedPaymentMethod
		{
			get => _selectedPaymentMethod;
			set
			{
				if (SetProperty(ref _selectedPaymentMethod, value))
				{
					((RelayCommand)ConfirmPurchaseCommand).RaiseCanExecuteChanged();
				}
			}
		}

		public ICommand GoBackCommand { get; }
		public ICommand IncreaseQuantityCommand { get; }
		public ICommand DecreaseQuantityCommand { get; }
		public ICommand ConfirmPurchaseCommand { get; }

		public BuyTicketViewModel(
			SuKien? suKien,
			LoaiVeSuKien? ticketType,
			INavigationService navService,
			IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;

			Event = suKien ?? new SuKien
			{
				MaSuKien = 202,
				TenSuKien = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
				DiaDiemToChuc = "Sân khấu ngoài trời - Đại học CNTT, TP. Thủ Đức",
				ThoiGianBatDau = new DateTime(2026, 12, 25, 19, 0, 0)
			};

			TicketType = ticketType ?? new LoaiVeSuKien
			{
				MaVe = 2,
				MaSuKien = 202,
				TenHangVe = "Vé VIP (Hàng đầu)",
				GiaVe = 350000,
				TongSoLuong = 50,
				SoLuongDaBan = 46
			};

			PaymentMethods = new ObservableCollection<PaymentMethodOption>
			{
				new PaymentMethodOption { Name = "Chuyển khoản ngân hàng", Description = "Quét mã VietQR xác nhận tự động", Icon = "\uE8C7" },
				new PaymentMethodOption { Name = "Ví điện tử MoMo", Description = "Thanh toán nhanh qua ứng dụng MoMo", Icon = "\uE8EA" },
				new PaymentMethodOption { Name = "VNPay / Thẻ ATM", Description = "Hỗ trợ thẻ nội địa và quốc tế", Icon = "\uE774" },
				new PaymentMethodOption { Name = "Tiền mặt tại quầy", Description = "Thanh toán trực tiếp tại bàn check-in", Icon = "\uE719" }
			};
			_selectedPaymentMethod = PaymentMethods.First();

			GoBackCommand = new RelayCommand(_ => _navService.GoBack());

			DecreaseQuantityCommand = new RelayCommand(
				execute: _ => Quantity--,
				canExecute: _ => Quantity > 1);

			IncreaseQuantityCommand = new RelayCommand(
				execute: _ => Quantity++,
				canExecute: _ => TicketType != null && Quantity < TicketType.SoLuongConLai);

			ConfirmPurchaseCommand = new RelayCommand(
				execute: _ => ConfirmPurchase(),
				canExecute: _ => TicketType != null
							&& SelectedPaymentMethod != null
							&& TicketType.SoLuongConLai > 0
							&& Quantity >= 1
							&& Quantity <= TicketType.SoLuongConLai);
		}

		private void ConfirmPurchase()
		{
			if (TicketType == null || SelectedPaymentMethod == null)
				return;

			bool confirmed = _dialogService.Confirm(
				$"Xác nhận đặt {Quantity} vé [{TicketType.TenHangVe}]?\n" +
				$"Phương thức: {SelectedPaymentMethod.Name}\n" +
				$"Tổng tiền: {TongTien:N0} đ",
				"Xác nhận thanh toán");

			if (!confirmed)
				return;

			try
			{
				var order = new ChiTietDatVe
				{
					User_id = AuthService.CurrentUser?.UserId ?? 0,
					MaVe = TicketType.MaVe,
					SoLuong = Quantity,
					PhuongThucTT = SelectedPaymentMethod.Name,
					NgayDatVe = DateTime.Now,
					TongTien = TongTien,
					TrangThai = SelectedPaymentMethod.Name == "Tiền mặt tại quầy" ? "Chờ Thanh Toán" : "Đã Thanh Toán"
				};

				TicketType.SoLuongDaBan += Quantity;
				OnPropertyChanged(nameof(TicketType));

				_dialogService.ShowInfo(
					$"Đặt vé thành công!\n" +
					$"- Hạng vé: {TicketType.TenHangVe} (x{Quantity})\n" +
					$"- Phương thức: {order.PhuongThucTT}\n" +
					$"- Tổng tiền: {order.TongTien:N0} đ\n" +
					$"- Trạng thái: {order.TrangThai}\n" +
					$"- Thời gian đặt: {order.NgayDatVe:HH:mm dd/MM/yyyy}",
					"Thành công");

				Quantity = TicketType.SoLuongConLai > 0 ? 1 : 0;
			}
			catch (Exception ex)
			{
				_dialogService.ShowError($"Có lỗi xảy ra khi đặt vé: {ex.Message}", "Lỗi thanh toán");
			}
		}
	}
}