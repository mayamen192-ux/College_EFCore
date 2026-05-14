using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
   public class Hostel
    {
        [Key]
        public int hostel_id { get; set; }
        [Required]
        public string hostel_name { get; set; }
        [Required]
        public int no_of_seat { get; set; }
      
        public  ICollection<Student> Students { get; set; }

        public  ICollection<Hostel> Hostels { get; set; }
    }
}
