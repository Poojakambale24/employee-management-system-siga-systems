using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Department { get; set; }

        public string Gender { get; set; }

        public DateTime DateOfJoining { get; set; }

        public bool IsActive { get; set; }

        public string ImagePath { get; set; }
    }
}