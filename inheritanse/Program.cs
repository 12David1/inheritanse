using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace inheritanse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            degreeStudent d1 = new degreeStudent();
            d1.fname = "david";
            d1.surname = "perry";
            d1.id = 1;
            d1.studentID = 100;
            d1.course = "IT";

            d1.attend();
            d1.study();
            d1.WriteExam();
            d1.writeThesis();
            Console.ReadLine();
        }
    }
}
