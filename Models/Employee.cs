using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OCMS2.Models
{
    public enum Department
    {
        Operations,
        Finance,
        Warehouse,
        HR,
        Administration
    }

    public enum EmployeeStatus
    {
        Active,
        OnLeave,
        Terminated
    }

    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public Department Department { get; set; }

        [Required]
        [StringLength(50)]
        public string Position { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Salary { get; set; }

        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.Now;

        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    }
}