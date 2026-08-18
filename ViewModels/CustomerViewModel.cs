using System.ComponentModel.DataAnnotations;

namespace OCMS2.ViewModels
{
    public class CustomerViewModel
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Magaca buuxa waa waajib")]
        [StringLength(150, ErrorMessage = "Magaca ma dhaafi karo 150 xaraf")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email-ka waa waajib")]
        [EmailAddress(ErrorMessage = "Fadlan geli email sax ah")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lambarka telefoonka waa waajib")]
        [Phone(ErrorMessage = "Fadlan geli lambar telefoon sax ah")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "Registered On")]
        public DateTime CreatedAt { get; set; }
    }
}