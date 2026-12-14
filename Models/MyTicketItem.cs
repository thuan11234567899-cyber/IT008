using System;

namespace DoAn_IT008.Models
{
	public class MyTicketItem
	{
		public int BookingId { get; set; }
		public string EventName { get; set; } = string.Empty;
		public string TicketTypeName { get; set; } = string.Empty;
		public int Quantity { get; set; } = 1;
		public decimal TotalAmount { get; set; }
		public string PaymentMethod { get; set; } = string.Empty;
		public DateTime StartTime { get; set; }
		public string Location { get; set; } = string.Empty;
		public string Status { get; set; } = "Đã Thanh Toán";
	}
}