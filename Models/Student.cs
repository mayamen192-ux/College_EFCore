using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
    public class Student
    {
        [Key]
      public int s_id { get; set;  }
        [Required]
      public string F_name { get; set; }
      public string L_name { get; set; }
        [Required]
       public string city { get; set; }
        [Required]
        public string state { get; set; }
        [Required]
        public string pin_code { get; set;  }
        [Required]
        public int phone_no { get; set; }
        [Required]
        public DateOnly BOD {  get; set; }
        [Required]
        public int age { get; set; }

        [ForeignKey("Faculty")]
        public  int f_id { get; set; }
       public  virtual Faculty Faculties { get; set; }

        [ForeignKey("Hostel")]
        public int hostel_ids { get; set; }

        public virtual Hostel Hostels { get; set; }

        public ICollection<Course> Courses{ get; set; }
    

    }
}
