using StudentsRepository.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsRepository.Validation
{
    public class StudentsValidation : IValidation
    {

        public string ValidateName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Name cannot be empty");

            if (input.Length < 2)
                throw new ArgumentException("Name must be at least 2 characters");

            if (input.Length > 10)
                throw new ArgumentException("Name cannot exceed 10 characters");

            if (!input.All(c => char.IsLetter(c)))
                throw new ArgumentException("Name can only contain letters");

            return input.Trim();
        }

        public bool ValidateRollNumber(int rollNumber, out string errorMessage)
        {
            if (rollNumber <= 0)
            {
                errorMessage = "Invalid roll number.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public char ValidateGrade(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Grade cannot be empty");

            if (input.Length > 1)
                throw new ArgumentException("Grade must be a single character");

            char grade = char.ToUpper(input[0]);

            if (!"ABCDF".Contains(grade))
                throw new ArgumentException("Grade must contain A,B,C,D or F");

            return grade;
        }

    }
}
