using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        public int EmployeeCount { get; set; }

        public int ProjectCount { get; set; }

        public string Icon { get; set; }
    }
}