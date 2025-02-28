using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1.Models
{
    public class CourseInstructor
    {
        public int InstructorId { get; set; }
        public int CourseId { get; set; }

        public string Evaluation { get; set; }
        [ForeignKey("InstructorId")]
        public Instructor Instructor { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; }


    }
}
