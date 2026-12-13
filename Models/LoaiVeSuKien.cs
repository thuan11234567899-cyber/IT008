using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_IT008.Models
{
	public class LoaiVeSuKien
	{
		public long MaVe { get; set; }
		public long MaSuKien { get; set; }
		public string TenHangVe { get; set; } = string.Empty;
		public decimal GiaVe { get; set; }
		public int TongSoLuong { get; set; }
		public int SoLuongDaBan { get; set; }

		public int SoLuongConLai => TongSoLuong - SoLuongDaBan;
		public bool ConVe => SoLuongConLai > 0;
		public string TrangThaiVe => ConVe ? $"Còn {SoLuongConLai}/{TongSoLuong} vé" : "Hết vé";
	}
}