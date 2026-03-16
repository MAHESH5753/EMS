using System.ComponentModel.DataAnnotations;

namespace EMS_API.ViewModels
{
  
    public class LoginViewModel
    {
       

        public int Id { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        public string Role { get; set; } = "";
    }
    public class RegisterViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; }
    }
}
