using System.ComponentModel.DataAnnotations;
using OCMS2.Models;

namespace OCMS2.ViewModels
{
    public class PaymentViewModel
    {
        public int PaymentId { get; set; }

        [Required(ErrorMessage = "Shipment waa waajib")]
        [Display(Name = "Shipment")]
        public int ShipmentId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount waa in ka weyn 0")]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public PaymentMethod Method { get; set; }

        [Display(Name = "Status")]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [Display(Name = "Paid At")]
        [DataType(DataType.Date)]
        public DateTime? PaidAt { get; set; }
    }
}