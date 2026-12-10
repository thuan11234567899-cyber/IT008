using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using DoAn_IT008.Models;

namespace DoAn_IT008.ViewModels
{
    public class AdminEventTicketsViewModel : BaseViewModel
    {
        public SuKien Event { get; set; }
        public ObservableCollection<LoaiVeSuKien> TicketTypes { get; set; }

        // null = đang Thêm mới; khác null = đang Sửa hạng vé đó
        private LoaiVeSuKien _editingTicket;

        public string FormTitle => _editingTicket == null
            ? "Thêm hạng vé mới"
            : $"Chỉnh sửa hạng vé #{_editingTicket.MaVe}";

        public string SaveButtonText => _editingTicket == null
            ? "Thêm hạng vé"
            : "Lưu thay đổi";

        // 3 chỉ số KPI (tự tính lại mỗi khi Thêm / Sửa / Xóa)
        public int TotalTickets => TicketTypes.Sum(t => t.TongSoLuong);
        public int TotalSold => TicketTypes.Sum(t => t.SoLuongDaBan);
        public decimal EstimatedRevenue => TicketTypes.Sum(t => t.SoLuongDaBan * t.GiaVe);

        // Các ô nhập liệu của Form (dùng string cho số để Validate bắt lỗi nhập chữ!)
        private string _tenHangVe = "";
        public string TenHangVe
        {
            get => _tenHangVe;
            set { _tenHangVe = value; OnPropertyChanged(); ClearError(); }
        }

        private string _giaVeText = "";
        public string GiaVeText
        {
            get => _giaVeText;
            set { _giaVeText = value; OnPropertyChanged(); ClearError(); }
        }

        private string _tongSoLuongText = "";
        public string TongSoLuongText
        {
            get => _tongSoLuongText;
            set { _tongSoLuongText = value; OnPropertyChanged(); ClearError(); }
        }

        private string _errorMessage = "";
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ICommand GoBackCommand { get; }
        public ICommand StartEditCommand { get; }
        public ICommand DeleteTicketTypeCommand { get; }
        public ICommand SaveTicketTypeCommand { get; }
        public ICommand ResetFormCommand { get; }

        public AdminEventTicketsViewModel(SuKien suKien = null)
        {
            Event = suKien ?? new SuKien
            {
                MaSuKien = 202,
                TenSuKien = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026"
            };

            TicketTypes = new ObservableCollection<LoaiVeSuKien>
            {
                new LoaiVeSuKien { MaVe = 1, MaSuKien = Event.MaSuKien, TenHangVe = "Vé Standard", GiaVe = 150000, TongSoLuong = 200, SoLuongDaBan = 145 },
                new LoaiVeSuKien { MaVe = 2, MaSuKien = Event.MaSuKien, TenHangVe = "Vé VIP (Hàng đầu)", GiaVe = 350000, TongSoLuong = 50, SoLuongDaBan = 38 },
                new LoaiVeSuKien { MaVe = 3, MaSuKien = Event.MaSuKien, TenHangVe = "Vé Early Bird", GiaVe = 100000, TongSoLuong = 100, SoLuongDaBan = 100 },
                new LoaiVeSuKien { MaVe = 4, MaSuKien = Event.MaSuKien, TenHangVe = "Vé Sinh Viên (Mới)", GiaVe = 80000, TongSoLuong = 60, SoLuongDaBan = 0 }
            };

            GoBackCommand = new RelayCommand(_ =>
            {
                MessageBox.Show("Quay lại màn hình Thông tin sự kiện");
            });

            StartEditCommand = new RelayCommand(param =>
            {
                if (param is LoaiVeSuKien ticket)
                    LoadToFormForEdit(ticket);
            });

            DeleteTicketTypeCommand = new RelayCommand(param =>
            {
                if (param is LoaiVeSuKien ticket)
                    DeleteTicketType(ticket);
            });

            SaveTicketTypeCommand = new RelayCommand(_ => SaveTicketType());
            ResetFormCommand = new RelayCommand(_ => ResetForm());
        }

        private void ClearError()
        {
            if (HasError) ErrorMessage = "";
        }

        private void RefreshKpis()
        {
            OnPropertyChanged(nameof(TotalTickets));
            OnPropertyChanged(nameof(TotalSold));
            OnPropertyChanged(nameof(EstimatedRevenue));
        }

        private void LoadToFormForEdit(LoaiVeSuKien ticket)
        {
            _editingTicket = ticket;
            TenHangVe = ticket.TenHangVe;
            GiaVeText = ticket.GiaVe.ToString("0");
            TongSoLuongText = ticket.TongSoLuong.ToString();
            ErrorMessage = "";

            OnPropertyChanged(nameof(FormTitle));
            OnPropertyChanged(nameof(SaveButtonText));
        }

        private void ResetForm()
        {
            _editingTicket = null;
            TenHangVe = "";
            GiaVeText = "";
            TongSoLuongText = "";
            ErrorMessage = "";

            OnPropertyChanged(nameof(FormTitle));
            OnPropertyChanged(nameof(SaveButtonText));
        }

        private void SaveTicketType()
        {
            // 1. Validate chặt chẽ
            if (string.IsNullOrWhiteSpace(TenHangVe))
            {
                ErrorMessage = "Vui lòng nhập tên hạng vé.";
                return;
            }

            if (!decimal.TryParse(GiaVeText, out decimal giaVe) || giaVe < 0)
            {
                ErrorMessage = "Giá vé phải là số hợp lệ lớn hơn hoặc bằng 0.";
                return;
            }

            if (!int.TryParse(TongSoLuongText, out int tongSoLuong) || tongSoLuong <= 0)
            {
                ErrorMessage = "Tổng số lượng vé phải là số nguyên lớn hơn 0.";
                return;
            }

            if (_editingTicket != null && tongSoLuong < _editingTicket.SoLuongDaBan)
            {
                ErrorMessage = $"Tổng số lượng không được nhỏ hơn số vé đã bán ({_editingTicket.SoLuongDaBan} vé).";
                return;
            }

            // 2. Thêm hoặc Cập nhật (bọc try-catch sẵn cho SQL)
            try
            {
                if (_editingTicket == null)
                {
                    long nextId = TicketTypes.Any() ? TicketTypes.Max(t => t.MaVe) + 1 : 1;
                    TicketTypes.Add(new LoaiVeSuKien
                    {
                        MaVe = nextId,
                        MaSuKien = Event.MaSuKien,
                        TenHangVe = TenHangVe.Trim(),
                        GiaVe = giaVe,
                        TongSoLuong = tongSoLuong,
                        SoLuongDaBan = 0
                    });
                }
                else
                {
                    int index = TicketTypes.IndexOf(_editingTicket);
                    if (index >= 0)
                    {
                        // Thay phần tử tại đúng vị trí để DataGrid tự cập nhật ngay lập tức
                        TicketTypes[index] = new LoaiVeSuKien
                        {
                            MaVe = _editingTicket.MaVe,
                            MaSuKien = _editingTicket.MaSuKien,
                            TenHangVe = TenHangVe.Trim(),
                            GiaVe = giaVe,
                            TongSoLuong = tongSoLuong,
                            SoLuongDaBan = _editingTicket.SoLuongDaBan
                        };
                    }
                }

                RefreshKpis();
                ResetForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Lỗi khi lưu hạng vé: {ex.Message}";
            }
        }

        private void DeleteTicketType(LoaiVeSuKien ticket)
        {
            // Chặn xóa hạng vé đã có người mua (bảo vệ khóa ngoại CHITIETDATVE!)
            if (ticket.SoLuongDaBan > 0)
            {
                MessageBox.Show(
                    $"Không thể xóa \"{ticket.TenHangVe}\" vì đã có {ticket.SoLuongDaBan} vé được bán.",
                    "Không thể xóa",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa hạng vé \"{ticket.TenHangVe}\"?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes)
                return;

            try
            {
                TicketTypes.Remove(ticket);
                if (_editingTicket == ticket)
                    ResetForm();

                RefreshKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể xóa hạng vé: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}