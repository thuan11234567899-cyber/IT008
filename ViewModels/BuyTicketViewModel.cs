using DoAn_IT008.Models;
using System;
using System.Collections.ObjectModel;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
    public class PaymentMethodOption
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
    }
    public  class BuyTicketViewModel : BaseViewModel
    {

        // phương thức thanh toán
       

        public SuKien Event { get; set; }
        public LoaiVeSuKien TicketType { get; set; }

        private int _quantity = 1;
        public int Quantity
        {
            get => _quantity;
            set
            {
                _quantity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TongTien));
            }
        }

        // thuộc tính tự tính theo Quantity * GiaVe
        public decimal TongTien => TicketType != null ? Quantity * TicketType.GiaVe : 0;

        // danh sách phương thức thanh toán
        public ObservableCollection<PaymentMethodOption> PaymentMethods { get; set; }

        private PaymentMethodOption _selectedPaymentMethod;
        public PaymentMethodOption SelectedPaymentMethod
        {
            get => _selectedPaymentMethod;
            set
            {
                _selectedPaymentMethod = value;
                OnPropertyChanged();
            }
        }

        public ICommand GoBackCommand { get; }
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand ConfirmPurchaseCommand { get; }

        public BuyTicketViewModel(SuKien suKien = null, LoaiVeSuKien ticketType = null)
        {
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
            SelectedPaymentMethod = PaymentMethods.First();

            GoBackCommand = new RelayCommand(_ =>
            {
                MessageBox.Show("Quay lại màn hình Thông tin sự kiện");
            });

            // chỉ cho bấm '-' khi số lượng lớn hơn 1
            DecreaseQuantityCommand = new RelayCommand(
                execute: _ => Quantity--,
                canExecute: _ => Quantity > 1
            );

            // chỉ cho bấm '+' khi số lượng < số lượng vé còn lại
            IncreaseQuantityCommand = new RelayCommand(
                execute: _ => Quantity++,
                canExecute: _ => TicketType != null && Quantity < TicketType.SoLuongConLai
                );

            ConfirmPurchaseCommand = new RelayCommand(
                    execute: _ => ConfirmPurchase(),
                    canExecute: _ => TicketType != null
                                && SelectedPaymentMethod != null
                                && TicketType.SoLuongConLai > 0
                                && Quantity >=1
                                && Quantity <= TicketType.SoLuongConLai
                );
        }
        private void ConfirmPurchase()
        {
            if (TicketType == null || SelectedPaymentMethod == null)
                return;

            var confirm = MessageBox.Show(
                $"Xác nhận đặt {Quantity} vé [{TicketType.TenHangVe}]?\n" +
                $"Phương thức: {SelectedPaymentMethod.Name}\n" +
                $"Tổng tiền: {TongTien:N0} đ",
                "Xác nhận thanh toán",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;
            try
            {
                var order = new ChiTietDatVe
                {
                    User_id = 1,
                    MaVe = TicketType.MaVe,
                    PhuongThucTT = SelectedPaymentMethod.Name,
                    NgayDatVe = DateTime.Now,
                    TongTien = TongTien,
                    TrangThai = SelectedPaymentMethod.Name == " Tiền mặt tại quầy" ? "Chờ Thanh Toán" : "Đã Thanh Toán"
                };

                // cập nhật số lượng đã bán
                TicketType.SoLuongDaBan += Quantity;
                OnPropertyChanged(nameof(TicketType)); // cập nhật trên UI

                MessageBox.Show(
                    $"Đặt vé thành công!\n" +
                    $"- Hạng vé: {TicketType.TenHangVe} (x{Quantity})\n" +
                    $"- Phương thức: {order.PhuongThucTT}\n" +
                    $"- Tổng tiền: {order.TongTien:N0} đ\n" +
                    $"- Trạng thái: {order.TrangThai}\n" +
                    $"- Thời gian đặt: {order.NgayDatVe:HH:mm dd/MM/yyyy}",
                    "Thành công",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Reset số lượng về 1 (nếu còn vé)
                Quantity = TicketType.SoLuongConLai > 0 ? 1 : 0;


            }
            catch(Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi đặt vé: {ex.Message}",
                    "Lỗi thanh toán",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

          

            
        }
    }
}
