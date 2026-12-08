using DoAn_IT008.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
    class EventDetailViewModel : BaseViewModel
    {
        private SuKien _event;
        public SuKien Event
        {
            get => _event;
            set
            {
                _event = value;
                OnPropertyChanged();
            }
        }

        // Danh sách hạng vé của các sự kiện
        public ObservableCollection<LoaiVeSuKien> TicketTypes { get; set; }


        // hạng vé người dùng đang click chọn
        private LoaiVeSuKien _selectedTicketType;

        public LoaiVeSuKien SelectedTicketType
        {
            get => _selectedTicketType;
            set
            {
                _selectedTicketType = value;
                OnPropertyChanged();
            }
        }

        public bool IsAdmin 
        { 
            get => _isAdmin;
            set { _isAdmin = value;
                OnPropertyChanged();    
            }
        }

        private bool _isAdmin;

        public ICommand GoBackCommand { get; }
        public ICommand BuyTicketCommand { get; }
        public ICommand ManageTicketsCommand     { get; }


        public EventDetailViewModel()
        {
            Event = new SuKien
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
                new LoaiVeSuKien { MaVe = 1, MaSuKien = 202, TenHangVe = "Vé Standard", GiaVe = 150000, TongSoLuong = 200, SoLuongDaBan = 145 },
                new LoaiVeSuKien { MaVe = 2, MaSuKien = 202, TenHangVe = "Vé VIP (Hàng đầu)", GiaVe = 350000, TongSoLuong = 50, SoLuongDaBan = 38 },
                new LoaiVeSuKien { MaVe = 3, MaSuKien = 202, TenHangVe = "Vé Early Bird", GiaVe = 100000, TongSoLuong = 100, SoLuongDaBan = 100 }
            };

            // Mặc định chọn sẵn hạng vé đầu tiên còn vé
            SelectedTicketType = TicketTypes.FirstOrDefault(v => v.ConVe);

            //1: Nút quay lại{
            GoBackCommand = new RelayCommand(_ =>
            {
                MessageBox.Show("Quai lại màn hình trang chủ / Danh Sách Sự Kiện");
            });

            //2: Nút mua vé ngay (CanExecute chỉ bấm được khi đã chọn vé và vé còn)
            BuyTicketCommand = new RelayCommand(
                execute: _ =>
            {
                MessageBox.Show(
                     $"Chuyển sang màn hình Mua vé:\n" +
                        $"- Sự kiện: {Event.TenSuKien}\n" +
                        $"- Hạng vé: {SelectedTicketType.TenHangVe}\n" +
                        $"- Giá: {SelectedTicketType.GiaVe:N0} đ",
                        "Xác nhận chọn vé");
            },
                canExecute: _ => SelectedTicketType != null && SelectedTicketType.ConVe
                );


            ManageTicketsCommand = new RelayCommand(_ =>
            {
                MessageBox.Show($"Mở màn hình Quản lý các vé của sự kiện #{Event.MaSuKien}");
            });
        }
    }
}
