 using System.ComponentModel.DataAnnotations;

namespace EMS.ViewModels
{
    public class EmployeeViewModel
    {
      
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee Code required")]
        public string EmpCode { get; set; }

        [Required(ErrorMessage = "Name required")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Designation { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        public bool IsActive { get; set; }
    }
}
