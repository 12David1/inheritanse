using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inheritanse
{
    internal class person
    {
        public string fname,surname;
        public int id;
        public void attend()
        {
            Console.WriteLine(fname+"is attending");
        }
       
    }
    class Student : person
    {
        public int studentID;
        public string course;
        public void study()
        {
            Console.WriteLine($"{fname}is studying{course}");
        }
        public void WriteExam()
        {
            Console.WriteLine($"{fname}{surname}is writing exams for{course}student id{studentID}");
        }

    }
    class Employee : person
    {
        public int employeeID;
        public string department;
        public void clockin()
        {
            Console.WriteLine($"{employeeID}clock in{department}");
        }
    }
    class admin : Employee
    {
        public void registerStudent()
        {
            Console.WriteLine($"{fname}");
        }
    }
    class Lecturer : Employee
    {
        public void lecturer()
        {
            Console.WriteLine(fname+"is giving a lectur");
        }
        public void markExams()
        {
            Console.WriteLine($"{fname}is marking exams");
        }
    }
    class degreeStudent:Student
    {
        public void writeThesis()
        {
            Console.WriteLine($"{fname}is writing thesis");
        }
    }
   
        
}
