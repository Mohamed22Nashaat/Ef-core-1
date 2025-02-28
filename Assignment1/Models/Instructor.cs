using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Bouns { get; set; }
        public decimal? Salary { get; set; }
        public string? Address { get; set; }
        public int? DepartmentId { get; set; }
        public int HourRate { get; set; }
        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }
        public ICollection<CourseInstructor> CourseInstructors { get; set; }
        public ICollection<Department> HeadOfDepartments { get; set; }
    }
}
