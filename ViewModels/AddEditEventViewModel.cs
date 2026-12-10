using DoAn_IT008.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
    public class AddEditEventViewModel : BaseViewModel
    {
        private readonly SuKien _editingEvent; // null = chế độ Thêm mới; khác null = chế độ Sửa

        public string PageTitle => _editingEvent == null
            ? "Thêm sự kiện mới"
            : $"Chỉnh sửa sự kiện #{_editingEvent.MaSuKien}";

        public string SaveButtonText => _editingEvent == null
            ? "Tạo sự kiện"
            : "Lưu thay đổi";

        // Danh sách giờ (00..23) và phút (00, 05, 10..55) cho ComboBox
        public List<string> Hours { get; } = Enumerable.Range(0, 24).Select(h => h.ToString("00")).ToList();
        public List<string> Minutes { get; } = Enumerable.Range(0, 12).Select(i => (i * 5).ToString("00")).ToList();

        private string _tenSuKien = "";
        public string TenSuKien
        {
            get => _tenSuKien;
            set { _tenSuKien = value; OnPropertyChanged(); ClearError(); }
        }

        private string _diaDiemToChuc = "";
        public string DiaDiemToChuc
        {
            get => _diaDiemToChuc;
            set { _diaDiemToChuc = value; OnPropertyChanged(); ClearError(); }
        }

        private string _moTa = "";
        public string MoTa
        {
            get => _moTa;
            set { _moTa = value; OnPropertyChanged(); }
        }

        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); ClearError(); }
        }

        private string _startHour = "18";
        public string StartHour
        {
            get => _startHour;
            set { _startHour = value; OnPropertyChanged(); ClearError(); }
        }

        private string _startMinute = "00";
        public string StartMinute
        {
            get => _startMinute;
            set { _startMinute = value; OnPropertyChanged(); ClearError(); }
        }

        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); ClearError(); }
        }

        private string _endHour = "21";
        public string EndHour
        {
            get => _endHour;
            set { _endHour = value; OnPropertyChanged(); ClearError(); }
        }

        private string _endMinute = "00";
        public string EndMinute
        {
            get => _endMinute;
            set { _endMinute = value; OnPropertyChanged(); ClearError(); }
        }

        // Thông báo lỗi Validate hiện khung đỏ trong form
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

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditEventViewModel(SuKien editingEvent = null)
        {
            _editingEvent = editingEvent;

            if (_editingEvent != null)
            {
                // Chế độ Sửa: đổ dữ liệu sự kiện cũ lên form
                TenSuKien = _editingEvent.TenSuKien;
                DiaDiemToChuc = _editingEvent.DiaDiemToChuc;
                MoTa = _editingEvent.MoTa;

                StartDate = _editingEvent.ThoiGianBatDau.Date;
                StartHour = _editingEvent.ThoiGianBatDau.Hour.ToString("00");
                StartMinute = ((_editingEvent.ThoiGianBatDau.Minute / 5) * 5).ToString("00");

                EndDate = _editingEvent.ThoiGianKetThuc.Date;
                EndHour = _editingEvent.ThoiGianKetThuc.Hour.ToString("00");
                EndMinute = ((_editingEvent.ThoiGianKetThuc.Minute / 5) * 5).ToString("00");
            }
            else
            {
                // Chế độ Thêm mới: gợi ý sẵn ngày mai 18:00 - 21:00
                StartDate = DateTime.Today.AddDays(1);
                EndDate = DateTime.Today.AddDays(1);
            }

            SaveCommand = new RelayCommand(_ => SaveEvent());
            CancelCommand = new RelayCommand(_ =>
            {
                MessageBox.Show("Quay lại màn hình Quản lý các sự kiện");
            });
        }

        private void ClearError()
        {
            if (HasError) ErrorMessage = "";
        }

        // Validate + Lưu sự kiện (có try-catch chuẩn)
        private void SaveEvent()
        {
            // 1. Validate dữ liệu nhập
            if (string.IsNullOrWhiteSpace(TenSuKien))
            {
                ErrorMessage = "Vui lòng nhập tên sự kiện.";
                return;
            }

            if (TenSuKien.Trim().Length > 100)
            {
                ErrorMessage = "Tên sự kiện không được vượt quá 100 ký tự.";
                return;
            }

            if (string.IsNullOrWhiteSpace(DiaDiemToChuc))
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

            // 2. Lưu dữ liệu (bọc try-catch sẵn cho lúc nối SQL)
            try
            {
                var savedEvent = _editingEvent ?? new SuKien();
                savedEvent.TenSuKien = TenSuKien.Trim();
                savedEvent.DiaDiemToChuc = DiaDiemToChuc.Trim();
                savedEvent.ThoiGianBatDau = startTime;
                savedEvent.ThoiGianKetThuc = endTime;
                savedEvent.MoTa = (MoTa ?? "").Trim();

                string actionText = _editingEvent == null ? "Thêm sự kiện mới" : "Cập nhật sự kiện";

                MessageBox.Show(
                    $"{actionText} thành công!\n" +
                    $"- Tên: {savedEvent.TenSuKien}\n" +
                    $"- Địa điểm: {savedEvent.DiaDiemToChuc}\n" +
                    $"- Thời gian: {savedEvent.ThoiGianBatDau:HH:mm dd/MM/yyyy} → {savedEvent.ThoiGianKetThuc:HH:mm dd/MM/yyyy}",
                    "Thành công",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Có lỗi xảy ra khi lưu sự kiện: {ex.Message}";
            }
        }
    }
}
