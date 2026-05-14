using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
    public class Course
    {
        [Key]
        public int course_id { get; set; }

        [Required]
        public string course_name { get; set; }
        [Required]
        public int durantion { get; set; }
        [ForeignKey("Department")]
        public int dept_ids { get; set; }
        public virtual Department Department { get; set; }
        public ICollection<Student> Students{ get; set; }   

    }
}
