using College_EFCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace College_EFCore
{
   public  class ApplicationDbContext :DbContext
    {
        //registered models
        public DbSet<Student> Students { get; set; }
        public DbSet<Faculty> Facutlies { get; set; }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Hostel> Hostels{ get; set; }
        public DbSet<Department> Departments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            //connection t database
            options.UseSqlServer(" Data Source=(localdb)\\MSSQLLOCALDB; Initial Catalog=College_EFCore; Integrated Security=true; TrustServerCertificate=True ");
        }
    }
}
