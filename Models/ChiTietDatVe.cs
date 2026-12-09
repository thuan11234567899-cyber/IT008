using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_IT008.Models
{
    public class ChiTietDatVe
    {
        int _maDatVe;
        long _user_id;
        long _maVe;
        string _phuongThucTT;
        DateTime _ngayDatVe;
        decimal _tongTien;
        string _trangThai;

        public int MaDatVe { get => _maDatVe; set => _maDatVe = value; }
        public long User_id { get => _user_id; set => _user_id = value; }
        public long MaVe { get => _maVe; set => _maVe = value; }
        public string PhuongThucTT { get => _phuongThucTT; set => _phuongThucTT = value; }
        public DateTime NgayDatVe { get => _ngayDatVe; set => _ngayDatVe = value; }
        public decimal TongTien { get => _tongTien; set => _tongTien = value; }
        public string TrangThai { get => _trangThai; set => _trangThai = value; }
    }
}
