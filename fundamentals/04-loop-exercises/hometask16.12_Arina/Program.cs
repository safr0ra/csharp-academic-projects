internal class Program
{
    private static void Main(string[] args)
    {

        #region Task 1

        double usdToEur = 0.92;
        double eurToUsd = 1.09;

        Console.WriteLine(" USD → EUR             EUR → USD");

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("{0,2} USD = {1,6:F2} EUR | {0,2} EUR = {2,6:F2} USD", i, i * usdToEur, i * eurToUsd);
        }

        #endregion

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        #region Task 2

        double x = -2.0;
        bool flag = true;

        Console.WriteLine("   X        Y");
        Console.WriteLine("----------------");

        while (x <= 0.5)
        {
            if (!flag)
                break;

            double y = -2.4 * x * x + 5 * x - 3;
            Console.WriteLine("{0,5:F1}   {1,8:F2}", x, y);

            x += 0.5;
        }

        #endregion

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        #region Task 3

        Console.WriteLine("The sum of 20 first positive numbers is:");

        int sum = 1;

        for (int i = 2; i <= 20; i++)
        {
            Console.WriteLine("{0} + {1} = {2}", sum, i, sum + i);
            sum += i;
        }

        #endregion

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        #region Task 4

        Console.Write("Type a number you would like to multiply (from 1 to 10): ");
        int number = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("{0} * {1} = {2}", number, i, number * i);
        }

        #endregion

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        #region Task 5

        Console.Write("    ");
        for (int i = 1; i <= 10; i++)
        Console.Write("{0,4}", i);

        Console.WriteLine();
        Console.WriteLine("--------------------------------------------");

        for (int i = 1; i <= 10; i++)
        {
            Console.Write("{0,3}|", i);

            for (int j = 1; j <= 10; j++)
            {
                Console.Write("{0,4}", i * j);
            }

            Console.WriteLine();
        }

        #endregion





















        Console.ReadLine();
    }
}