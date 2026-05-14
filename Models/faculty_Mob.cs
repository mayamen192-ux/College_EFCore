using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
  public class faculty_Mob
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [foreignKey]
        public int F_ID { get; set; }

        [key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int mobile_number {  get; set; }
        

    }
}
