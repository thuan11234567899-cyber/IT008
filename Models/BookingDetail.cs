using System;

namespace DoAn_IT008.Models
{
	public class BookingDetail
	{
		public int BookingId { get; set; }
		public long UserId { get; set; }
		public long TicketId { get; set; }
		public int Quantity { get; set; }
		public string PaymentMethod { get; set; } = string.Empty;
		public DateTime BookingDate { get; set; }
		public decimal TotalAmount { get; set; }
		public string Status { get; set; } = string.Empty;
	}
}