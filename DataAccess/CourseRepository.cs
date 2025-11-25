using EF_CodeFirst_Task.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst_Task.DataAccess
{
    public class CourseRepository
    {
        public void Add (Course c)
        {
            using var db = new AppDbContext();
            db.Courses.Add(c);
            db.SaveChanges();
        }

        public List<Course> GetAll()
        {
            using var db = new AppDbContext();
            return db.Courses.Include(x=>x.Students).ToList();
        }

        public Course GetById(int id) 
        {
            using var db = new AppDbContext();
            return db.Courses.Include(x => x.Students)
                       .FirstOrDefault(x => x.Id == id);
        }
    }
}
