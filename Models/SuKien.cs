using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_IT008.Models
{
    public class SuKien
    {
        long _maSuKien;
        string _tenSuKien;
        string _moTa;
        string _diaDiemToChuc;
        DateTime _thoiGianBatDau;
        DateTime _thoiGianKetThuc;
        

        public long MaSuKien { get => _maSuKien; set => _maSuKien = value; }
        public string TenSuKien { get => _tenSuKien; set => _tenSuKien = value; }
        public string MoTa { get => _moTa; set => _moTa = value; }
        public string DiaDiemToChuc { get => _diaDiemToChuc; set => _diaDiemToChuc = value; }
        public DateTime ThoiGianBatDau { get => _thoiGianBatDau; set => _thoiGianBatDau = value; }
        public DateTime ThoiGianKetThuc { get => _thoiGianKetThuc; set => _thoiGianKetThuc = value; }
        public bool IsEnded => ThoiGianKetThuc < DateTime.Now;
        public string TrangThaiText => IsEnded ? "Đã kết thúc" : "Sắp diễn ra";
    }
}
