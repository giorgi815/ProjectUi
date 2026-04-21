using StudentsRepository.Interface;
using StudentsRepository.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace StudentsRepository
{
    public class SRepository : IStudentRepository
    {
        private readonly List<Student> _students;
        private readonly string _filePath;
        private readonly object _lock = new();

        public SRepository(string filePath, List<Student> students)
        {
            _filePath = filePath;
            _students = students;
        }

        public static async Task<SRepository> CreateAsync(string filePath)
        {
            var students = await LoadStudentData(filePath);
            return new SRepository(filePath, students);
        }


        public async Task<int> AddStudent(Student newStudent)
        {

            if (newStudent == null)
                throw new ArgumentException(nameof(newStudent));

            lock (_lock)
            {
                var newId = _students.Any() ? _students.Max(x => x.RollNumber) + 1 : 1;
                newStudent.RollNumber = newId;
                _students.Add(newStudent);
            }

            await SaveData();

            return newStudent.RollNumber;


        }

        public List<Student> GetAllStudents()
        {
            lock (_lock)
            {
                return _students.ToList();
            }

        }

        public Student GetRollNumber(int rollNumber)
        {

            lock (_lock)
            {
                var student = _students.FirstOrDefault(v => v.RollNumber == rollNumber);

                if (student == null)
                    throw new ArgumentException("Student not found");

                return student;
            }
        }

        public async Task<int> UpdateGrade(Student student)
        {

            lock (_lock)
            {
                var students = _students.FirstOrDefault(v => v.RollNumber == student.RollNumber);
                if (students == null)
                    throw new Exception("Student not found");
                students.Grade = student.Grade;
            }

            await SaveData();

            return student.RollNumber;
        }


        #region
        private static async Task<List<Student>> LoadStudentData(string filePath)
        {

            if (!File.Exists(filePath))
                return new List<Student>();

            using FileStream stream = File.OpenRead(filePath);
            var data = await JsonSerializer.DeserializeAsync<List<Student>>(stream) ?? new List<Student>();

            return data ?? new List<Student>();

        }





        private async Task SaveData()
        {
            using FileStream stream = File.Create(_filePath);

            await JsonSerializer.SerializeAsync(stream, _students, new JsonSerializerOptions
            {
                WriteIndented = true
            });

        }
        #endregion

    }
}
