using System;

namespace DoAn_IT008.Models
{
	public class EventTicketType
	{
		public long TicketId { get; set; }
		public long EventId { get; set; }
		public string TicketTypeName { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public int TotalQuantity { get; set; }
		public int SoldQuantity { get; set; }

		public int RemainingQuantity => TotalQuantity - SoldQuantity;
		public bool IsAvailable => RemainingQuantity > 0;
		public string TicketStatus => IsAvailable ? $"Còn {RemainingQuantity}/{TotalQuantity} vé" : "Hết vé";
	}
}