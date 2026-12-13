using System;

namespace DoAn_IT008.Models
{
	public class Event
	{
		public long EventId { get; set; }
		public string EventName { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Location { get; set; } = string.Empty;
		public DateTime StartTime { get; set; }
		public DateTime EndTime { get; set; }

		public bool IsEnded => EndTime < DateTime.Now;
		public string StatusText => IsEnded ? "Đã kết thúc" : "Sắp diễn ra";
	}
}