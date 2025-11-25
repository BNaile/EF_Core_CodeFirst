using EF_CodeFirst_Task.DataAccess;
using EF_CodeFirst_Task.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst_Task.Business
{
    public class StudentService
    {
        private readonly StudentRepository _repo = new();

        public void CreateStudent(string surname, int age, string email, int courseId)
        {
            var s = new Student
            {
                Surname = surname,
                Age = age,
                Email = email,
                CourseId = courseId
            };

            _repo.Add(s);
        }

        public List<Student> GetStudents()
        {
            return _repo.GetAll();
        }
    }
}
