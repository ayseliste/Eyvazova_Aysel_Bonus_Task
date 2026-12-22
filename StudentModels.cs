using System;

namespace TelebeSiyahisi
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    public class StudentDto
    {
        public string Name { get; set; }
        public string Age { get; set; }
        public string Email { get; set; }
    }

    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message) : base(message)
        {
        }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base("E-poçt artıq var: " + email)
        {
        }
    }
}