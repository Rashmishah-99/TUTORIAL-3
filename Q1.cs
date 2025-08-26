using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    // Task 1: Create a class
    internal class Q1
    {
        // Task 2: Private data members
        private string model;
        private string color;
        private double price;

        // Task 3: Public methods
        public void SetDetails(string m, string c, double p)
        {
            model = m;
            color = c;
            price = p;
        }

        public void ShowDetails()
        {
            Console.WriteLine($"Model: {model}, Color: {color}, Price: {price}");
        }
    }

    // Task 4: Demo class
    class Car
    {
        static void Main(string[] args)
        {
            // Task 5: Create two objects
            Q1 car1 = new Q1();
            Q1 car2 = new Q1();

            car1.SetDetails("Swift", "Red", 500000);
            car2.SetDetails("i20", "White", 700000);

            car1.ShowDetails();
            car2.ShowDetails();
        }
    }
}




