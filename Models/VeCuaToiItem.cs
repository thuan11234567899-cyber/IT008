using System;

namespace DoAn_IT008.Models
{
    public class VeCuaToiItem
    {
        public int MaDatVe { get; set; }
        public string TenSuKien { get; set; } = string.Empty;
        public string TenHangVe { get; set; } = string.Empty;
        public int SoLuong { get; set; } = 1;
        public decimal TongTien { get; set; }
        public string PhuongThucTT { get; set; } = string.Empty;
        public DateTime ThoiGianBatDau { get; set; }
        public string DiaDiemToChuc { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "Đã Thanh Toán";
    }
}