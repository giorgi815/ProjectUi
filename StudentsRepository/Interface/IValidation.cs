using System;
using System.Collections.Generic;
using System.Text;

namespace StudentsRepository.Interface
{
    public interface IValidation
    {
        string ValidateName(string input);
        bool ValidateRollNumber(int rollNumber, out string errorMessage);
        char ValidateGrade(string input);
    }
}
