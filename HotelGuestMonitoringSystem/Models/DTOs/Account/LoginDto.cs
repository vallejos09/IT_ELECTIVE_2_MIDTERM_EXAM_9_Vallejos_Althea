using System.ComponentModel.DataAnnotations;

namespace HotelGuestMonitoringSystem.Models.DTOs.Account
{
    public class LoginDto
    {
        [Required]
        [Display(Name = "Username or Email")]
        public string UsernameOrEmail { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
