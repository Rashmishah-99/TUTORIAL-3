using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    class Students
    {
        public int EnrollmentNo { get; set; }
        public string Name { get; set; }

        public Students(int enrolNo, string name)
        {
            EnrollmentNo = enrolNo;
            Name = name;
        }
        public void Display()
        {
            Console.WriteLine($"Enrollment No: {EnrollmentNo}, Name: {Name}");
        }
    }
        internal class Q7
    {
        static void Main(string[] args)
        { 
        Students s1 = new Students(101, "Rashmi");
            s1.Display();

            s1.EnrollmentNo = 102; 
            s1.Name = "Priya";

            Console.WriteLine("\nAfter updating details:");
            s1.Display();

            Console.ReadKey();
        }
    }
}
