

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace College_EFCore.Models
{
    public class Faculty
    {
        [Key]
        public int F_id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string department { get; set; } 
        [Required]
        public double salary { get; set; }
      
        public ICollection<Student> Students { get; set; }

        [ForeignKey("Department")]
      public int dep_id { get; set; }
        
      public virtual Department Departments { get; set; }

    
  
        public virtual Faculty Faculties { get; set; }

        public ICollection<Subject> subjects { get; set; }

    }
}
