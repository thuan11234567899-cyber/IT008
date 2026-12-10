using DoAn_IT008.Models;
using System;
using System.Windows;
using System.Windows.Input;

namespace DoAn_IT008.ViewModels
{
    public class MyInfoViewModel : BaseViewModel
    {
        private ThongTinNguoiDung _currentUser; // Dữ liệu gốc của người dùng

        private string _hoTen = string.Empty;
        public string HoTen
        {
            get => _hoTen;
            set
            {
                _hoTen = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TenVietTat)); // Đổi tên thì cập nhật avatar viết tắt
            }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        private string _soDienThoai = string.Empty;
        public string SoDienThoai
        {
            get => _soDienThoai;
            set { _soDienThoai = value; OnPropertyChanged(); }
        }

        private DateTime? _ngaySinh;
        public DateTime? NgaySinh
        {
            get => _ngaySinh;
            set { _ngaySinh = value; OnPropertyChanged(); }
        }

        private string _diaChi = string.Empty;
        public string DiaChi
        {
            get => _diaChi;
            set { _diaChi = value; OnPropertyChanged(); }
        }

        public string VaiTro => _currentUser.VaiTro;

        public string TenVietTat // Lấy 2 chữ cái đầu/cuối làm avatar
        {
            get
            {
                var parts = HoTen.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) return "US";
                if (parts.Length == 1) return parts[0][0].ToString().ToUpper();
                return $"{parts[0][0]}{parts[^1][0]}".ToUpper();
            }
        }

        public ICommand SaveInfoCommand { get; }
        public ICommand ResetInfoCommand { get; }

        public MyInfoViewModel(ThongTinNguoiDung? user = null)
        {
            // Dữ liệu mẫu mặc định nếu chưa truyền vào
            _currentUser = user ?? new ThongTinNguoiDung
            {
                UserId = 1,
                HoTen = "Nguyễn Văn A",
                Email = "nguyenvana@example.com",
                SoDienThoai = "0901234567",
                NgaySinh = new DateTime(2005, 5, 15),
                DiaChi = "TP. Hồ Chí Minh",
                VaiTro = "Thành viên"
            };

            LoadFromUser(_currentUser);

            SaveInfoCommand = new RelayCommand(_ => SaveInfo(), _ => !string.IsNullOrWhiteSpace(HoTen));
            ResetInfoCommand = new RelayCommand(_ => LoadFromUser(_currentUser));
        }

        private void LoadFromUser(ThongTinNguoiDung user) // Đổ dữ liệu lên form
        {
            HoTen = user.HoTen;
            Email = user.Email;
            SoDienThoai = user.SoDienThoai;
            NgaySinh = user.NgaySinh;
            DiaChi = user.DiaChi;
        }

        private void SaveInfo() // Lưu thay đổi vào model
        {
            _currentUser.HoTen = HoTen.Trim();
            _currentUser.Email = Email.Trim();
            _currentUser.SoDienThoai = SoDienThoai.Trim();
            _currentUser.NgaySinh = NgaySinh;
            _currentUser.DiaChi = DiaChi.Trim();

            MessageBox.Show("Cập nhật thông tin cá nhân thành công!", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}