using StudentService.Interface;
using StudentsRepository;
using StudentsRepository.Interface;
using StudentsRepository.Models;
using StudentsRepository.Validation;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentService
{
    public class StudentService : IStudentInterface
    {

        private readonly IStudentRepository _repository;
        private readonly IValidation _validation;

        public StudentService(IStudentRepository repository, IValidation validation)
        {
            _repository = repository;
            _validation = validation;
        }

        public async Task<int> AddStudent(Student student)
        {
            student.Name = _validation.ValidateName(student.Name);

            if (!_validation.ValidateRollNumber(student.RollNumber, out string error))
                throw new ArgumentException(error);

            student.Grade = _validation.ValidateGrade(student.Grade.ToString());

            return await _repository.AddStudent(student);
        }

        public List<Student> GetAllStudents()
        {
            return _repository.GetAllStudents();
        }

        public Student GetStudentByRollNumber(int rollNumber)
        {
            if (!_validation.ValidateRollNumber(rollNumber, out string error))
                throw new ArgumentException(error);

            var student = _repository.GetRollNumber(rollNumber);

            if (student == null)
                throw new Exception("Student not found");

            return student;
        }

        public async Task<int> UpdateGrade(int rollNumber, char grade)
        {
            if (!_validation.ValidateRollNumber(rollNumber, out string error))
                throw new ArgumentException(error);

            grade = _validation.ValidateGrade(grade.ToString());

            var student = _repository.GetRollNumber(rollNumber);

            if (student == null)
                throw new Exception("Student not found");

            student.Grade = grade;

            return await _repository.UpdateGrade(student);
        }
    }
}
