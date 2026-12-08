using System;

namespace Task_Progression
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Арифмитическая прогрессия");

            ArithProgression ap1 = new ArithProgression();
            ap1.PrintProgression(10);

            ArithProgression ap2 = new ArithProgression(5);
            ap2.PrintProgression(10);

            Console.WriteLine("\nГеометрическая прогрессия");

            GeomProgression gp1 = new GeomProgression();
            gp1.PrintProgression(10);

            GeomProgression gp2 = new GeomProgression(3);
            gp2.PrintProgression(10);

            Console.WriteLine("\nГеометрическая прогрессия со знаменателем 150:");
            GeomProgression gp3 = new GeomProgression(150);
            gp3.PrintProgression(6);   // до переполнения

            Console.ReadKey();
        }
    }
}


namespace Task_Progression
{
    class Progression
    {
        protected long first;
        protected long cur;

        public Progression()
        {
            first = 0;
            cur = 0;
        }

        public virtual long FirstValue()
        {
            cur = first;
            return cur;
        }

        public virtual long NextValue()
        {
            return ++cur;
        }

        public void PrintProgression(int n)
        {
            if (n <= 0) return;

            long a = FirstValue();
            Console.Write(a);

            for (int i = 2; i <= n; i++)
            {
                a = NextValue();
                Console.Write(" " + a);
            }
            Console.WriteLine();
        }
    }

    class ArithProgression : Progression
    {
        protected long inc;

        public ArithProgression()
        {
            inc = 1;
        }

        public ArithProgression(long increment)
        {
            inc = increment;
        }

        public override long NextValue()
        {
            cur = cur + inc;
            return cur;
        }
    }

    class GeomProgression : Progression
    {
        protected long ratio;

        public GeomProgression()
        {
            ratio = 2;
            first = 2;
        }

        public GeomProgression(long multiplier)
        {
            ratio = multiplier;
            first = multiplier;
        }

        public override long FirstValue()
        {
            cur = first;
            return cur;
        }

        public override long NextValue()
        {
            cur = cur * ratio;
            return cur;
        }
    }
}