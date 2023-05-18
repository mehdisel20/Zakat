using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Model
{
    public class RegisterModel
    {
        [Required(ErrorMessage = "User Name is required")]
        public string? Username { get; set; }

        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }

        public string?SocialNumber { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }
        [Phone]
        public string? Phone { get; set; }
        public string? Name { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public String? DataofBirth { get; set; }
       
        public String? Address { get; set; }
        public String? Locality { get; set; }
        public String? Country { get; set; }
        public String? Entity { get; set; }
        public String? IdFiscal { get; set; }
        public String? IdFiscalNiDi { get; set; }


    }
}
