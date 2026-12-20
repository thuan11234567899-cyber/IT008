using DoAn_IT008.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Models.Services
{
    public static class BookingService
    {
        private static readonly List<BookingDetail> _bookings = new()
        {
			// 2 đơn đặt vé mẫu cho user (UserId = 2) và admin (UserId = 1)
			new BookingDetail
            {
                BookingId = 101,
                UserId = 2,
                TicketId = 4, // Vé VIP sự kiện #202
				Quantity = 2,
                PaymentMethod = "Ví điện tử MoMo",
                BookingDate = new DateTime(2026, 12, 10, 14, 30, 0),
                TotalAmount = 700000m,
                Status = "Đã Thanh Toán"
            },
            new BookingDetail
            {
                BookingId = 102,
                UserId = 1,
                TicketId = 1, // Vé Thường sự kiện #201
				Quantity = 1,
                PaymentMethod = "Tiền mặt tại quầy",
                BookingDate = new DateTime(2026, 12, 12, 9, 15, 0),
                TotalAmount = 120000m,
                Status = "Chờ Thanh Toán"
            }
        };

        public static bool CreateBooking(long userId, long ticketId, int quantity, string paymentMethod, out BookingDetail? createOrder, out string errorMessage)
        {
            createOrder = null;
            errorMessage = string.Empty;
            var ticketType = EventService.GetTicketTypesById(ticketId);
            if (ticketType == null)
            {
                errorMessage = "Không tìm thấy hạng vé";
                return false;
            }

            if (quantity <= 0)
            {
                errorMessage = "Số lượng phải lớn hơn 0";
                return false;
            }

            if (quantity > ticketType.RemainingQuantity)
            {
                errorMessage = $"Chỉ còn lại {ticketType.RemainingQuantity} khả dụng.";
                return false;
            }

            // số lượng vé đã bán
            ticketType.SoldQuantity += quantity;
            // tạo bản ghi mới
            createOrder = new BookingDetail
            {
                BookingId = _bookings.Any() ? _bookings.Max(b => b.BookingId) + 1 : 101,
                UserId = userId,
                TicketId = ticketId,
                Quantity = quantity,
                PaymentMethod = paymentMethod,
                BookingDate = DateTime.Now,
                TotalAmount = quantity * ticketType.Price,
                Status = paymentMethod == "Tiền mặt tại quầy "? "Chờ thanh toán" : "Đã thanh toán"
            };
            _bookings.Add(createOrder);
            return true;
        }

        // Lấy danh sách vé đã mua của từng user
        public static List<MyTicketItem> GetTicketsByUser(long userId)
        {
            var result = new List<MyTicketItem>();
            foreach (var b in _bookings.Where(x => x.UserId == userId).OrderByDescending( x=> x.BookingDate))
            {
                var ticketType = EventService.GetTicketTypesById(b.TicketId);
                var ev = ticketType != null ? EventService.GetEventById(ticketType.EventId) : null;
                // lấy Id vé và ID sự kiện
                // đấy vào result
                result.Add(
                    new MyTicketItem
                    {
                        BookingId = b.BookingId,
                        EventName = ev?.EventName ?? "Sự kiện không xác định",
                        TicketTypeName = ticketType?.TicketTypeName ?? "Hạng vé",
                        Quantity = b.Quantity,
                        TotalAmount = b.TotalAmount,
                        PaymentMethod = b.PaymentMethod,
                        StartTime = ev?.StartTime ?? b.BookingDate,
                        Location = ev?.Location ?? string.Empty,
                        Status = b.Status
                    }
                );
            }
            return result;
        }

        public static bool CancelBooking(int bookingId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var booking = _bookings.FirstOrDefault(b => b.BookingId == bookingId);
            if (booking == null)
            {
                errorMessage = "không tìm thấy đơn đặt vé";
                return false;
            }

            if (booking.Status == "Đã hủy")
            {
                errorMessage = "Vé này đã được hủy";
                return false;
            }

            booking.Status = "Đã hủy";
            var ticketType = EventService.GetTicketTypesById(booking.TicketId);
            if (ticketType != null)
            {
                ticketType.SoldQuantity = Math.Max(0, ticketType.SoldQuantity - booking.Quantity);
            }

            return true;

        }
    }
}
