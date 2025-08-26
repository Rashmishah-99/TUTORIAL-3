using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    class Line
    {
        private double length;

        public Line()
        {
            Console.WriteLine("Object is being Created, length = 10");
            length = 10;
        }
        public void setLength(double len)
        {
            length = len;
        }
        public double getLength()
        {
            return length;
        }
    }

    internal class Q6
    {
        static void Main(string[] args)
        {
            Line line = new Line();
            Console.WriteLine("Length of line: " + line.getLength());
            line.setLength(6);
            Console.WriteLine("length of line: " + line.getLength());
            Console.ReadKey();
        }
    }
}
