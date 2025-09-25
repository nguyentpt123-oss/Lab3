using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Student
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        private static int nextID = 1;
        public static int TotalStudents { get; private set; } = 0;
        public DateTime EnrollmentDate { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public static string TotalStudent { get; internal set; }
        public int StudentId { get; }

        public Student()
        {
            StudentID = 99;
            FirstName = "John";
            LastName = "Doe";
            DateOfBirth = null;
            TotalStudents++;
        }
        public Student(int studentId, string firstName, string lastName, DateTime? dateOfBirth = null)
        {
            StudentID = studentId;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            TotalStudents++;
        }
    }
}
