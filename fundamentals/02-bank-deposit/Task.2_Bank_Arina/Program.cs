using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        {
            Console.OutputEncoding = Encoding.UTF8;

            int d;
            double income, result, euro, percent;

            Console.Write("Your contribution amount is (€): ");
            euro = Convert.ToInt32(Console.ReadLine());

            if (euro < 1000)
            {
                Console.WriteLine("The minimum contribution amount is 1000 €!");
                Console.Write("Your contribution amount is (€): ");
                euro = Convert.ToInt32(Console.ReadLine());
            }
            if (euro >= 10000)
            {
                Console.WriteLine("In your interest rate will be added +1%");
            }
            else if (euro >= 5000)
            {
                Console.WriteLine("In your interest rate will be added +0.5%");
            }

            Console.Write("Interest rate (annual %): ");
            percent = Convert.ToInt32(Console.ReadLine());

            if (euro >= 10000)
            {
                percent = percent + 1;
            }
            else if (euro >= 5000)
            {
                percent = percent + 0.5;
            }

            Console.Write("Specify the duration of the deposit (days): ");
            d = Convert.ToInt32(Console.ReadLine());

            if (d < 30)
            {
                Console.WriteLine("Due to short duration of the deposit iterest rate would not be included");
                percent = 0;
            }

            income = (double)euro * percent / 100 * d / 365;
            income = Math.Round(income, 2);

            Console.WriteLine("Your income is: {0} €", income);

            result = euro + income;
            result = Math.Round(result, 2);
            Console.Write("Amount at the end of the deposit term: {0} €", result);

            Console.ReadKey();

        }

    }
}