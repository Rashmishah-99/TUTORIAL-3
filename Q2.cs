using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    class Clock
    {
        private int hour, min, sec;
        public Clock()
        {
            hour = 12; min = 0; sec = 0;
        }
        public Clock(int h, int m, int s)
        {
            hour = h; min = m; sec = s;
        }
        public void Increment()
        {
            sec++;
            if (sec == 60) { sec = 0; min++; }
            if (min == 60) { min = 0; hour++; }
            if (hour == 24) { hour = 0; }
        }
        public void Display() => Console.WriteLine($"{hour:D2}:{min:D2}:{sec:D2}");
        public int GetHour() => hour;
        public int GetMin() => min;
        public int GetSec() => sec;
    }
    internal class Q2
    {
        static void Main(string[] args)
        {
            Clock c1 = new Clock();
            c1.Display();
            c1.Increment();
            c1.Display(); 

            Clock c2 = new Clock(10, 30, 45);
            c2.Display(); 
            c1.Increment();
            c1.Display(); 
        }
    }
}
