using StudentService;
using StudentService.Interface;
using StudentsRepository;
using StudentsRepository.Models;
using StudentsRepository.Validation;

namespace ProjectUi
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var filePath = @"C:\Users\gioch\source\repos\ProjectUi\Data\Data.json";

            IStudentInterface service = new StudentService.StudentService(await SRepository.CreateAsync(filePath), new StudentsValidation());

            while (true)
            {
                Console.WriteLine("\n1. Add\n2. View\n3. Search\n4. Update\n5. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Roll: ");
                    int roll = int.Parse(Console.ReadLine());

                    Console.Write("Grade: ");
                    char grade = Console.ReadLine()[0];

                    await service.AddStudent(new Student
                    {
                        Name = name,
                        RollNumber = roll,
                        Grade = grade
                    });
                }
                else if (choice == "2")
                {
                    var students = service.GetAllStudents();

                    foreach (var s in students)
                        Console.WriteLine($"{s.Name} | {s.RollNumber} | {s.Grade}");
                }
                else if (choice == "3")
                {
                    Console.Write("Roll: ");
                    int roll = int.Parse(Console.ReadLine());

                    var s = service.GetStudentByRollNumber(roll);
                    Console.WriteLine($"{s.Name} | {s.RollNumber} | {s.Grade}");
                }
                else if (choice == "4")
                {
                    Console.Write("Roll: ");
                    int roll = int.Parse(Console.ReadLine());

                    Console.Write("Grade: ");
                    char grade = Console.ReadLine()[0];

                    await service.UpdateGrade(roll, grade);
                }
                else if (choice == "5")
                {
                    return;
                }
            }

        }
    }
}
