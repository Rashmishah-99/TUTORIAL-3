using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    class Student
    {
        int rollNo;
        string name;
        double marks;

        public Student(int r, string n, double m)
        {
            rollNo = r;
            name = n;
            marks = m;
        }

        public void Display()
        {
            Console.WriteLine($"Roll No: {rollNo}, Name: {name}, Marks: {marks}");
        }
    }

    internal class Q4
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\nFive Students:");
            Student s1 = new Student(1, "Rashmi", 95);
            Student s2 = new Student(2, "Priya", 94);
            Student s3 = new Student(3, "Aakrit", 93);
            Student s4 = new Student(4, "Bivek", 92);
            Student s5 = new Student(5, "Ritu", 91);

            s1.Display();
            s2.Display();
            s3.Display();
            s4.Display();
            s5.Display();

            Console.ReadKey();
        }
    }
}