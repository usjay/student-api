using Student_Registration_System.Models;

namespace Student_Registration_System.Services
{
    public class StudentService
    {
        private static List<Student> students = new List<Student>();

        public List<Student> GetAll() => students;

        public void Add(Student student)
        {
            student.Id = students.Count + 1;
            students.Add(student);
        }

        public void Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
                students.Remove(student);
        }
    }
}
