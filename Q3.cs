using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    class Student
    {
        private int rollNo;
        private string name;
        private double marks;

        public Student(int roll, string name, double marks)
        {
            this.rollNo = roll;
            this.name = name;
            this.marks = marks;
        }
    public void Display()
        {
            Console.WriteLine($"Roll No: {rollNo}, Name: {name}, Marks: {marks},");
        }
    }
    internal class Q3
    {
        static void Main(string[] args)
        {
            Student s = new Student(1, "Rashmi" , 95.5);
                s.Display();
            }
        }
    }
