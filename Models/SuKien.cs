using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace DoAn_IT008.Models
{
	public class SuKien
	{
		public long MaSuKien { get; set; }
		public string TenSuKien { get; set; } = string.Empty;
		public string MoTa { get; set; } = string.Empty;
		public string DiaDiemToChuc { get; set; } = string.Empty;
		public DateTime ThoiGianBatDau { get; set; }
		public DateTime ThoiGianKetThuc { get; set; }

		public bool IsEnded => ThoiGianKetThuc < DateTime.Now;
		public string TrangThaiText => IsEnded ? "Đã kết thúc" : "Sắp diễn ra";
	}
}