using System;

namespace TestAlfic
{
    class Program
    {
        public double Square(double x, double n)
        {
            return x * x - n;
        }
        public double prime(double x)
        {
            return 2 * x;
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            double x0 = 20;
            double epsilon = 0.00001;
            Console.WriteLine($"La racine de 9 est : {p.FindRoot(x0, 9.0, epsilon)} à {epsilon} près");
            Console.ReadKey();
        }

        public double FindRoot(double x0, double n, double epsilon)
        {
            double h = Square(x0,n) / prime(x0);
            while(Math.Abs(h) > epsilon)
            {
                h = Square(x0, n) / prime(x0);
                x0 = x0 - h;
            }

            return x0;
        }
    }
}
