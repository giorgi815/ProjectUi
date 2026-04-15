using StudentsRepository.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsRepository.Interface
{
    public interface IStudentRepository
    {
        Task<int> AddStudent(Student newStudent);
        List<Student> GetAllStudents();
        Student GetRollNumber(int rollNumber);
        Task<int> UpdateGrade(Student student);
    }
}
