using System.ComponentModel.DataAnnotations;
namespace BroadbandBazaar.Models
{
    public class OperatorRegistrationViewModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [Phone]
        public string Mobile { get; set; }

        [Required]
        public string Location { get; set; }
        public string JoinDate { get; set; }
        public bool IsActive { get; set; } 
        public string PinCode { get; set; }
        public string OTP { get; set; }
        public string IsVerified { get; set; } = "Pending";
    }
}