using HotelGuestMonitoringSystem.Models;
using HotelGuestMonitoringSystem.Models.Entities;

namespace HotelGuestMonitoringSystem.Repositories
{
    public class GuestRepository : IGuestRepository
    {
        private static List<Guest> _guests = new List<Guest>();
        private static int _nextId = 1;

        public List<Guest> GetAll()
        {
            return _guests;
        }

        public Guest GetById(int id)
        {
            return _guests.FirstOrDefault(g => g.Id == id);
        }

        public void Add(Guest guest)
        {
            guest.Id = _nextId;
            guest.GuestNumber = "G-" + _nextId.ToString("D4");
            _nextId++;
            _guests.Add(guest);
        }

        public void Update(Guest guest)
        {
            var existing = GetById(guest.Id);
            if (existing == null) return;

            existing.FirstName = guest.FirstName;
            existing.LastName = guest.LastName;
            existing.ContactNumber = guest.ContactNumber;
            existing.RoomNumber = guest.RoomNumber;
            existing.NumberOfGuests = guest.NumberOfGuests;
            existing.ExpectedCheckOutDate = guest.ExpectedCheckOutDate;
            existing.Notes = guest.Notes;
            existing.Status = guest.Status;
            existing.ActualCheckOutDateTime = guest.ActualCheckOutDateTime;
        }

        public List<Guest> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return _guests;

            term = term.ToLower();
            return _guests.Where(g =>
                g.GuestNumber.ToLower().Contains(term) ||
                g.FirstName.ToLower().Contains(term) ||
                g.LastName.ToLower().Contains(term) ||
                g.RoomNumber.ToLower().Contains(term)
            ).ToList();
        }
    }
}