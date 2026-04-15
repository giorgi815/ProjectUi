using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsRepository.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int RollNumber { get; set; }
        public char Grade { get; set; }
    }
}
