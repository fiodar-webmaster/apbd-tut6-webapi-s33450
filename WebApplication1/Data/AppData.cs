
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public static class AppData
    {
        public static List<Room> Rooms { get; set; } = new()
        {
            new Room { Id = 1, Name = "Room 101", BuildingCode = "A", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Conference 12", BuildingCode = "A", Floor = 3, Capacity = 12, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Workshop Hall", BuildingCode = "C", Floor = 1, Capacity = 40, HasProjector = true, IsActive = false },
            new Room { Id = 5, Name = "Training 7", BuildingCode = "B", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true }
        };

        public static List<Reservation> Reservations { get; set; } = new()
        {
            new Reservation
            {
                Id = 1,
                RoomId = 1,
                OrganizerName = "Anna Kowalska",
                Topic = "Intro to C#",
                Date = new DateTime(2026, 5, 10),
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(11, 0, 0),
                Status = "confirmed"
            },
            new Reservation
            {
                Id = 2,
                RoomId = 2,
                OrganizerName = "John Smith",
                Topic = "HTTP and REST Workshop",
                Date = new DateTime(2026, 5, 10),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(12, 30, 0),
                Status = "planned"
            },
            new Reservation
            {
                Id = 3,
                RoomId = 3,
                OrganizerName = "Maria Nowak",
                Topic = "Public Speaking",
                Date = new DateTime(2026, 5, 11),
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(16, 0, 0),
                Status = "confirmed"
            },
            new Reservation
            {
                Id = 4,
                RoomId = 5,
                OrganizerName = "David Lee",
                Topic = "Consultation Session",
                Date = new DateTime(2026, 5, 12),
                StartTime = new TimeSpan(8, 30, 0),
                EndTime = new TimeSpan(9, 30, 0),
                Status = "cancelled"
            }
        };
    }
}