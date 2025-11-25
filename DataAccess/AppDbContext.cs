using EF_CodeFirst_Task.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst_Task.DataAccess
{
    public class AppDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-1G0CBQC\\SQLEXPRESS;Initial Catalog=StudentCourses_db;Integrated Security = true ;Trust Server Certificate = true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                   .HasOne(s => s.Course)
                   .WithMany(c => c.Students)
                   .HasForeignKey(s => s.CourseId);
        }

        public DbSet <Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }



        

    }
}
