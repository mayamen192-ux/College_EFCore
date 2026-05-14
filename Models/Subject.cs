using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
    public class Subject
    {
        [Key]
        public int subject_id { get; set; }
        [Required]
        public  string subject_name { get; set;}
        [ForeignKey("Faculty")]
        public  int f_idd { get; set; }


        public virtual Faculty faculty { get; set; }
      

    }
}
