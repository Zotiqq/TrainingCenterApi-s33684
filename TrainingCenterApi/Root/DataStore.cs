using TrainingCenterApi.Models;

namespace TrainingCenterApi
{
    public static class DataStore
    {
        public static List<Room> Rooms = new List<Room>
        {
            new Room { Id = 1, Name = "Grand Lecture Hall", BuildingCode = "A", Floor = 0, Capacity = 150, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "Computer Lab 102", BuildingCode = "A", Floor = 1, Capacity = 25, HasProjector = true, IsActive = true },
            new Room { Id = 3, Name = "Seminar Room 204", BuildingCode = "B", Floor = 2, Capacity = 15, HasProjector = false, IsActive = true },
            new Room { Id = 4, Name = "Brainstorm Space", BuildingCode = "B", Floor = 2, Capacity = 8, HasProjector = true, IsActive = true },
            new Room { Id = 5, Name = "Archive Room", BuildingCode = "C", Floor = -1, Capacity = 5, HasProjector = false, IsActive = false }
        };

        public static List<Reservation> Reservations = new List<Reservation>
        {
            new Reservation { Id = 1, RoomId = 1, OrganizerName = "Alice Smith", Topic = "Introduction to AI", Date = new DateTime(2026, 05, 10), StartTime = new TimeSpan(09, 0, 0), EndTime = new TimeSpan(11, 0, 0), Status = "confirmed" }
        };
    }
}