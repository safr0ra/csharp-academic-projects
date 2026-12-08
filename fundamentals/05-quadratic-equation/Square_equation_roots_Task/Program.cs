internal class Program
{
    private static void Main(string[] args)
    {
        double a, b, c, x1 = 0, x2 = 0, D;

        Console.WriteLine("This program solves a quadratic equation given user-entered data");
        Console.WriteLine("Formula: ax^2 + bx + c = 0");

        Console.WriteLine("Your initial data:");
        Console.Write("a = ");
        a = Convert.ToDouble(Console.ReadLine());
        while (a == 0)
        {
            Console.WriteLine("Inappropriate data for a quadratic equation. a cannot equal 0");
            Console.Write("a = ");
            a = Convert.ToDouble(Console.ReadLine());
        }
        Console.Write("b = ");
        b = Convert.ToDouble(Console.ReadLine());
        Console.Write("c = ");
        c = Convert.ToDouble(Console.ReadLine());

        D = Math.Pow(b, 2) - 4 * a * c;
        D = Math.Round(D, 2);
        Console.WriteLine("D = {0}^2 - 4 * {1} * {2} = {3}", b, a, c, D);
        if (D == 0)
        {
            x1 = -b / (2 * a);
            x1 = Math.Round(x1, 2);
            Console.WriteLine("x1 = -({0}) / (2 * {1}) = {2}", b, a, x1);
            Console.Write("The answer: x1 = {0}", x1);
        }
        else if (D > 0)
        {
            x1 = (-b + Math.Sqrt(D))/( 2 * a);
            x1 = Math.Round(x1, 2);
            Console.WriteLine("x1 = (-({0}) + {1})/(2 * {2}) = {3}", b, Math.Sqrt(D), a, x1);
            x2 = (-b - Math.Sqrt(D)) / (2 * a);
            x2 = Math.Round(x2, 2);
            Console.WriteLine("x2 = (-({0}) - {1})/(2 * {2}) = {3}", b, Math.Sqrt(D), a, x2);
            Console.Write("The answer: x1 = {0}, x2 = {1}", x1, x2);
        }
        else if ( D<0)
        {
            Console.WriteLine("D<0. There are no roots of the solution");
            Console.ReadKey();
            return;
        }


        Console.ReadKey();
    }
}