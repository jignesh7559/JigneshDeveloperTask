using System.ComponentModel.DataAnnotations;

namespace EmployeeTask.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string? EmployeeCode { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only letters allowed")]
        public string FirstName { get; set; }

        public string? MiddleName { get; set; }

        public string? LastName { get; set; }

        [Required(ErrorMessage = "DOB is required")]
        [DataType(DataType.Date)]
        public DateTime? DOB { get; set; }
        public int? Age { get; set; }    
        public string Gender { get; set; }

        [Required(ErrorMessage = "Contact No is required")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Enter valid 10 digit number")]

        public string ContactNo { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string? Email { get; set; }

        public string? PhotoPath { get; set; }
    }
}