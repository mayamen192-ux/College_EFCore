using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
    public class Department
    {
        [Key]
        public int department_id { get; set; }
        [Required]
        public string department_name { get; set; }
        [ForeignKey("Faculty")]
        public int f_ids { get; set; }

        public ICollection<Faculty> Faculties { get; set; }


        public ICollection<Exam> Exams { get; set; } 
        
        public ICollection<Course>Courses { get; set; }
    }
}
