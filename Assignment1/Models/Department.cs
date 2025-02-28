using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime HiringDate { get; set; }
        public int? InstructorId { get; set; }
        [ForeignKey("InstructorId")]
        public Instructor HeadInstructor { get; set; }
        
        public ICollection<Student> Students { get; set; } = new HashSet<Student>();
        
        public ICollection<Instructor> Instructors { get; set; } = new HashSet<Instructor>();

    }
}
