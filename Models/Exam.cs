using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace College_EFCore.Models
{
   public class Exam
    {
        [Key]
        public string exam_code {  get; set; }
        [Required]
        public int time {  get; set; }
        [Required]
        public DateOnly date {  get; set; }
        [Required]
        public int room {  get; set; }
        [ForeignKey("Department")]
        public int dept_id { get; set; }

       public virtual Department departments { get; set; }

    }
}
