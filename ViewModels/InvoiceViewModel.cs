using System.ComponentModel.DataAnnotations;

namespace OCMS2.ViewModels
{
    public class InvoiceViewModel
    {
        public int InvoiceId { get; set; }

        [Required(ErrorMessage = "Payment waa waajib")]
        [Display(Name = "Payment")]
        public int PaymentId { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Invoice Number")]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Display(Name = "Issued Date")]
        [DataType(DataType.Date)]
        public DateTime IssuedDate { get; set; } = DateTime.Now;
    }
}