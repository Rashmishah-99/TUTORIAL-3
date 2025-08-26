using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TUTORIAL_3
{
    class Product
    {
        int pcode;
        string pname, mname;

        public Product(int pcd, string pnm, string mnm)
        {
            pcode = pcd;
            pname = pnm;
            mname = mnm;
        }
        public void Display()
        {
            Console.WriteLine("\nProduct Code:= P" + pcode.ToString("000"));
            Console.WriteLine("Product Name:=" + pname);
            Console.WriteLine("Manufacture Name:= " + mname);
        }
    }
    internal class Q5
    {
        static void Main(string[] args)
        {
            int n = args.Length;

            if (n < 3)
            {
                Console.WriteLine("Syntax Error\n");
                Console.WriteLine("Must Have THREE Arguments\n");
                Console.WriteLine("Please, Write as [csc TestProduct ProductCode ProductName Manufacturer] \n");
            }
            else
            {
                int pcd = Convert.ToInt32(args[0]);
                string pnm = args[1];
                string mnm = args[2];

                Product p = new Product(pcd, pnm, mnm);
                p.Display();

                Console.Read();
            }
        }
    }
}
