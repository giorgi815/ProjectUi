using StudentsRepository;
using StudentsRepository.Models;

namespace ProjectUi
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var filePath = @"C:\Users\gioch\source\repos\ProjectUi\Data\Data.json";

            var repo = await SRepository.CreateAsync(filePath);

            //var students = repo.GetAllStudents();

            //foreach (var student in students)
            //{
            //    Console.WriteLine($"ID:{student.Id},Name:{student.Name}Roll Number:{student.RollNumber},Grade:{student.Grade}");
            //}

            //var students = repo.GetRollNumber(102);

            //Console.WriteLine($"{students.RollNumber},{students.Name},{students.Grade}");


            var students = new Student
            {
                Id = 1,
                Grade = 'A',
                Name = "Name4",
                RollNumber = 106
            };

            repo.AddStudent(students);

        }
    }
}
