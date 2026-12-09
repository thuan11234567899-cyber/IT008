using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_IT008.Models
{
    public class LoaiVeSuKien
    {
        long _maVe;
        long _maSuKien;
        string _tenHangVe;
        decimal _giaVe;
        int _tongSoLuong;
        int _soLuongDaBan;

        public long MaVe { get => _maVe; set => _maVe = value; }
        public long MaSuKien { get => _maSuKien; set => _maSuKien = value; }
        public string TenHangVe { get => _tenHangVe; set => _tenHangVe = value; }
        public decimal GiaVe { get => _giaVe; set => _giaVe = value; }
        public int TongSoLuong { get => _tongSoLuong; set => _tongSoLuong = value; }
        public int SoLuongDaBan { get => _soLuongDaBan; set => _soLuongDaBan = value; }

        public int SoLuongConLai => TongSoLuong - SoLuongDaBan;
        public bool ConVe => SoLuongConLai > 0; // 1: còn vé, 0: hết vé
        public string TrangThaiVe => ConVe ? $"Còn {SoLuongConLai}/{TongSoLuong} vé" : "Hết vé";

    }

}
