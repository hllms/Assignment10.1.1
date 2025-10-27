using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment10._1._1
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string StudentID { get; set; }

        public Student() { }
        public Student(string name, int age, string studentID)
        {
            Name = name;
            Age = age;
            StudentID = studentID;
        }
        public override string ToString()
        {
            return $"Name: {Name}, Age: {Age}, Student ID: {StudentID}";
        }
    }
}
