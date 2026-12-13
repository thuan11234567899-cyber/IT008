using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_IT008.Models
{
	public class ChiTietDatVe
	{
		public int MaDatVe { get; set; }
		public long User_id { get; set; }
		public long MaVe { get; set; }
		public int SoLuong { get; set; }
		public string PhuongThucTT { get; set; } = string.Empty;
		public DateTime NgayDatVe { get; set; }
		public decimal TongTien { get; set; }
		public string TrangThai { get; set; } = string.Empty;
	}
}