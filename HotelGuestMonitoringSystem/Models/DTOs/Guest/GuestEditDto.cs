using System.ComponentModel.DataAnnotations;

namespace HotelGuestMonitoringSystem.Models.DTOs.Guest
{
    public class GuestEditDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }

        [Required]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Number of guests must be between 1 and 20.")]
        [Display(Name = "Number of Guests")]
        public int NumberOfGuests { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Expected Check-out Date")]
        public DateTime ExpectedCheckOutDate { get; set; }

        public string Notes { get; set; }
    }
}