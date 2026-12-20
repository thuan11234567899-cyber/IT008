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

		public Event Event { get; set; }
		public EventTicketType TicketType { get; set; }

		private int _quantity = 1;
		public int Quantity
		{
			get => _quantity;
			set
			{
				if (SetProperty(ref _quantity, value))
				{
					OnPropertyChanged(nameof(TotalAmount));
					((RelayCommand)DecreaseQuantityCommand).RaiseCanExecuteChanged();
					((RelayCommand)IncreaseQuantityCommand).RaiseCanExecuteChanged();
					((RelayCommand)ConfirmPurchaseCommand).RaiseCanExecuteChanged();
				}
			}
		}

		public decimal TotalAmount => TicketType != null ? Quantity * TicketType.Price : 0;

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
			Event? suKien,
			EventTicketType? ticketType,
			INavigationService navService,
			IDialogService dialogService)
		{
			_navService = navService;
			_dialogService = dialogService;

			Event = suKien ?? new Event
			{
				EventId = 202,
				EventName = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
				Location = "Sân khấu ngoài trời - Đại học CNTT, TP. Thủ Đức",
				StartTime = new DateTime(2026, 12, 25, 19, 0, 0)
			};

			TicketType = ticketType ?? new EventTicketType
			{
				TicketId = 2,
				EventId = 202,
				TicketTypeName = "Vé VIP (Hàng đầu)",
				Price = 350000,
				TotalQuantity = 50,
				SoldQuantity = 46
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
				canExecute: _ => TicketType != null && Quantity < TicketType.RemainingQuantity);

			ConfirmPurchaseCommand = new RelayCommand(
				execute: _ => ConfirmPurchase(),
				canExecute: _ => TicketType != null
							&& SelectedPaymentMethod != null
							&& TicketType.RemainingQuantity > 0
							&& Quantity >= 1
							&& Quantity <= TicketType.RemainingQuantity);
		}

		private void ConfirmPurchase()
		{
			if (TicketType == null || SelectedPaymentMethod == null)
				return;

			bool confirmed = _dialogService.Confirm(
				$"Xác nhận đặt {Quantity} vé [{TicketType.TicketTypeName}]?\n" +
				$"Phương thức: {SelectedPaymentMethod.Name}\n" +
				$"Tổng tiền: {TotalAmount:N0} đ",
				"Xác nhận thanh toán");

			if (!confirmed)
				return;

			try
			{
				int purchasedQty = Quantity;
				long currentUserId = AuthService.CurrentUser?.UserId ?? 0;

				bool success = BookingService.CreateBooking(
					currentUserId,
					TicketType.TicketId,
					purchasedQty,
					SelectedPaymentMethod.Name,
					out BookingDetail? order,
					out string error
					);

				if ( !success || order == null)
				{
					_dialogService.ShowWarning(error, "Không thể đặt vé");
					return;
				}


				OnPropertyChanged(nameof(TicketType));
                Quantity = TicketType.RemainingQuantity > 0 ? 1 : 0;

                _dialogService.ShowInfo(
                    $"Đặt vé thành công! (Mã đơn: #ĐV-{order.BookingId})\n" +
                    $"- Hạng vé: {TicketType.TicketTypeName} (x{purchasedQty})\n" +
                    $"- Phương thức: {order.PaymentMethod}\n" +
                    $"- Tổng tiền: {order.TotalAmount:N0} đ\n" +
                    $"- Trạng thái: {order.Status}\n" +
                    $"- Thời gian đặt: {order.BookingDate:HH:mm dd/MM/yyyy}",
                    "Thành công");



            }
			catch (Exception ex)
			{
				_dialogService.ShowError($"Có lỗi xảy ra khi đặt vé: {ex.Message}", "Lỗi thanh toán");
			}
		}
	}
}