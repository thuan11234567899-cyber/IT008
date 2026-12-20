using DoAn_IT008.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Services
{
    public static class EventService
    {
        private static readonly List<Event> _events = new()
        {
            new Event
            {
                EventId = 201,
                EventName = "Đêm Nhạc Acoustic Mùa Đông 2026",
                Location = "Hội trường A - Đại học CNTT (UIT)",
                StartTime = new DateTime(2026, 12, 20, 18, 30, 0),
                EndTime = new DateTime(2026, 12, 20, 22, 0, 0),
                Description = "Chương trình giao lưu âm nhạc Acoustic cuối năm dành cho sinh viên và khách mời."
            },
            new Event
            {
                EventId = 202,
                EventName = "Live Concert: Giai Điệu Tuổi Trẻ UIT 2026",
                Location = "Sân khấu ngoài trời - Khu đô thị ĐHQG",
                StartTime = new DateTime(2026, 12, 25, 19, 0, 0),
                EndTime = new DateTime(2026, 12, 25, 22, 30, 0),
                Description = "Đêm nhạc kết nối sinh viên toàn khu đô thị Đại học Quốc gia với sự góp mặt của nhiều ban nhạc."
            },
            new Event
            {
                EventId = 203,
                EventName = "Hội thảo Khởi nghiệp & Công nghệ AI",
                Location = "Đại học Quốc gia TP.HCM",
                StartTime = new DateTime(2027, 1, 5, 14, 0, 0),
                EndTime = new DateTime(2027, 1, 5, 17, 30, 0),
                Description = "Chia sẻ kinh nghiệm xây dựng sản phẩm công nghệ và gọi vốn cho sinh viên."
            },
            new Event
            {
                EventId = 198,
                EventName = "Workshop Lập Trình WPF & MVVM Thực Chiến",
                Location = "Phòng E3.2 - Trường ĐH CNTT",
                StartTime = new DateTime(2026, 11, 15, 8, 0, 0),
                EndTime = new DateTime(2026, 11, 15, 11, 30, 0),
                Description = "Hướng dẫn kiến trúc MVVM cho đồ án IT008."
            },
            new Event
            {
                EventId = 205,
                EventName = "Giải Chạy Bộ Sinh Viên UIT Run 2027",
                Location = "Công viên Hồ Đá - TP. Thủ Đức",
                StartTime = new DateTime(2027, 1, 10, 6, 0, 0),
                EndTime = new DateTime(2027, 1, 10, 10, 0, 0),
                Description = "Giải chạy bộ gây quỹ học bổng sinh viên vượt khó."
            }
        };

        private static readonly List<EventTicketType> _ticketTypes = new()
        {
			// Hạng vé cho sự kiện #201
			new EventTicketType { TicketId = 1, EventId = 201, TicketTypeName = "Vé Thường", Price = 120000, TotalQuantity = 150, SoldQuantity = 80 },
            new EventTicketType { TicketId = 2, EventId = 201, TicketTypeName = "Vé VIP", Price = 250000, TotalQuantity = 50, SoldQuantity = 20 },

			// Hạng vé cho sự kiện #202
			new EventTicketType { TicketId = 3, EventId = 202, TicketTypeName = "Vé Standard", Price = 150000, TotalQuantity = 200, SoldQuantity = 145 },
            new EventTicketType { TicketId = 4, EventId = 202, TicketTypeName = "Vé VIP (Hàng đầu)", Price = 350000, TotalQuantity = 50, SoldQuantity = 38 },
            new EventTicketType { TicketId = 5, EventId = 202, TicketTypeName = "Vé Early Bird", Price = 100000, TotalQuantity = 100, SoldQuantity = 100 },
            new EventTicketType { TicketId = 6, EventId = 202, TicketTypeName = "Vé Sinh Viên (Mới)", Price = 80000, TotalQuantity = 60, SoldQuantity = 0 },

			// Hạng vé cho sự kiện #203
			new EventTicketType { TicketId = 7, EventId = 203, TicketTypeName = "Vé Tham Dự (Miễn phí)", Price = 0, TotalQuantity = 120, SoldQuantity = 45 },

			// Hạng vé cho sự kiện #198
			new EventTicketType { TicketId = 8, EventId = 198, TicketTypeName = "Vé Workshop", Price = 50000, TotalQuantity = 80, SoldQuantity = 80 },

			// Hạng vé cho sự kiện #205
			new EventTicketType { TicketId = 9, EventId = 205, TicketTypeName = "Cự ly 5KM", Price = 100000, TotalQuantity = 300, SoldQuantity = 120 },
            new EventTicketType { TicketId = 10, EventId = 205, TicketTypeName = "Cự ly 10KM", Price = 180000, TotalQuantity = 150, SoldQuantity = 65 }
        };


        // CRUD cho (SUKIEN)
        public static List<Event> GetAllEvents() => _events.ToList();
        public static Event? GetEventById(long eventID)
            => _events.FirstOrDefault(e => e.EventId == eventID);

        public static Event AddEvent(Event newEvent)
        {
            newEvent.EventId = _events.Any() ? _events.Max(e => e.EventId) + 1 : 1;
            _events.Add(newEvent);
            return newEvent;
        }

        public static bool UpdateEvent (Event updatedEvent)
        {
            var existing = GetEventById(updatedEvent.EventId);
            if (existing == null) return false;
             
            existing.EventName      = updatedEvent.EventName;
            existing.Location       = updatedEvent.Location;
            existing.StartTime      = updatedEvent.StartTime;
            existing.EndTime        = updatedEvent.EndTime;
            existing.Description    = updatedEvent.Description;

            return true;
        }

        public static bool DeleteEvent (long eventId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var existing = GetEventById(eventId);
            if (existing == null) 
            {
                errorMessage = "Không tìm thấy dữ liệu";
                return false;
            }

            bool hasSoldTickets = _ticketTypes.Any(t => t.EventId == eventId && t.SoldQuantity > 0);
            if (hasSoldTickets )
            {
                errorMessage = "Không thể xóa sự kiện đã có người mua vé";
                return false;
            }

            _ticketTypes.RemoveAll(t => t.EventId == eventId);
            _events.Remove(existing);
            return true;
        }

        // CRUD HANG VE (LOAIVESUKIEN)
        public static List<EventTicketType> GetTicketTypesByEvent(long eventId)
            => _ticketTypes.Where(t => t.EventId == eventId).ToList();

        public static EventTicketType? GetTicketTypesById(long ticketID)
            => _ticketTypes.FirstOrDefault(t => t.TicketId == ticketID);

        public static EventTicketType AddTicketType( EventTicketType newTicket)
        {
            newTicket.TicketId = _ticketTypes.Any() ? _ticketTypes.Max(t => t.TicketId) + 1 : 1;
            _ticketTypes.Add(newTicket);
            return newTicket;
        }

        public static bool UpdateTicketType(EventTicketType updatedTicket , out string errrorMessage)
        {
            errrorMessage = string.Empty;
            var existing = GetTicketTypesById(updatedTicket.TicketId);
            if (existing == null)
            {
                errrorMessage = "Không tìm thấy hạng vé";
                return false;
            }

            if (updatedTicket.TotalQuantity < existing.SoldQuantity)
            {
                errrorMessage = $"Tổng số lượng vé không được nhỏ hơn số vé đã bán ({existing.SoldQuantity} vé).";
                return false;
            }

            existing.TicketTypeName = updatedTicket.TicketTypeName;
            existing.Price = updatedTicket.Price;
            existing.TotalQuantity = updatedTicket.TotalQuantity;
            return true;
        }

        public static bool DeleteTicketType(EventTicketType deletedTicketType, out string errrorMessage)
        {
            errrorMessage = string.Empty;
            var existing = GetTicketTypesById(deletedTicketType.TicketId);
            if (existing == null)
            {
                errrorMessage = "Không tìm thấy hạng vé";
                return false;
            }

            if (existing.SoldQuantity >0)
            {
                errrorMessage = $"Không thể xóa ({existing.TicketTypeName}) vì đã có ({existing.TotalQuantity}) vé được bán";
                return false;
            }

            _ticketTypes.Remove(existing);
            return true;
        }
    }
}
