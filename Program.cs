using EF_CodeFirst_Task.Business;

namespace EF_CodeFirst_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Console.WriteLine("Hello, World!");

            var courseService = new CourseService();
            var studentService = new StudentService();

           
            courseService.CreateCourse("C# Basics", "Başlanğıc kurs");

          
            studentService.CreateStudent("Nailə", 20, "nail@mail.com", 1);
            studentService.CreateStudent("Leyla", 22, "leyla@mail.com", 1);

            
            var students = studentService.GetStudents();
            foreach (var s in students)
            {
                Console.WriteLine($"{s.Surname} - Kurs: {s.Course.Name}");
            }
        }
    }
}
