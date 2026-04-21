using StudentsRepository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentService.Interface
{
    public interface IStudentInterface
    {
        Task<int> AddStudent(Student student);
        List<Student> GetAllStudents();
        Student GetStudentByRollNumber(int rollNumber);
        Task<int> UpdateGrade(int rollNumber, char grade);
    }
}
