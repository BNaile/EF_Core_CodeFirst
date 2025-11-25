using EF_CodeFirst_Task.DataAccess;
using EF_CodeFirst_Task.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_CodeFirst_Task.Business
{
    public class CourseService
    {
        private readonly CourseRepository _repo = new();

        public void CreateCourse(string name, string description)
        {
            var course = new Course
            {
                Name = name,
                Description = description,
                Students = new List<Student>()
            };

            _repo.Add(course);
        }

        public List<Course> GetCourses()
        {
            return _repo.GetAll();
        }
    }
}
