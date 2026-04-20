using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTask.Models
{

    [Table("education")]
    public class Education
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }   // FK

        public string Degree { get; set; }
        public int PassingYear { get; set; }
        public decimal Percentage { get; set; }
    }
}