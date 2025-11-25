using EF_CodeFirst_Task.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst_Task.DataAccess
{
    public class StudentRepository
    {
        public void Add (Student s)
        {
            using var db = new AppDbContext ();
            db.Students.Add(s);
            db.SaveChanges();

        }
        public void Delete (int id)
        {
            using var db = new AppDbContext();
            var st = db.Students.Find(id);
            if (st == null) return;

            db.Students.Remove(st);
            db.SaveChanges();
        }
        public List<Student> GetAll()
        {
            using var db = new AppDbContext();
            return db.Students.Include(x => x.Course).ToList();
        }

        public Student GetById(int id)
        {
            using var db = new AppDbContext();
            return db.Students.Include(x => x.Course)
                              .FirstOrDefault(x => x.Id == id);
        }
    } 
}
