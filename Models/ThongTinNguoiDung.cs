using System;

namespace DoAn_IT008.Models
{
    public class ThongTinNguoiDung
    {
        public int UserId { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public DateTime? NgaySinh { get; set; }
        public string DiaChi { get; set; } = string.Empty;
        public string VaiTro { get; set; } = "Người dùng";
    }
}