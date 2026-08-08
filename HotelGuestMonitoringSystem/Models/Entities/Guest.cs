namespace HotelGuestMonitoringSystem.Models.Entities
{
    public class Guest
    {
        public int Id { get; set; }
        public string GuestNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string ContactNumber { get; set; }
        public string RoomNumber { get; set; }
        public int NumberOfGuests { get; set; }
        public DateTime CheckInDateTime { get; set; }
        public DateTime ExpectedCheckOutDate { get; set; }
        public DateTime? ActualCheckOutDateTime { get; set; }
        public GuestStatus Status { get; set; }
        public string Notes { get; set; }
    }
}
