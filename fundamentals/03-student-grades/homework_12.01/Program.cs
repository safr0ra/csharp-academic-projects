internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Enter the number of students: ");
        int N = Convert.ToInt32(Console.ReadLine());

        while (N <= 0)
        {
            Console.WriteLine("Number of students must be positive.");
            Console.Write("Enter the number of students: ");
            N = Convert.ToInt32(Console.ReadLine());
        }

        int[] scores = new int[N];
        int[] grades = new int[N];

        int grade4 = 0;
        int grade5 = 0;

        Random rnd = new Random();

        for (int i = 0; i < N; i++)
        {
            scores[i] = rnd.Next(0, 101);
        }

        Console.WriteLine("\nNumber of students = {0}", N);

        for (int i = 0; i < N; i++)
        {
            if (scores[i] >= 91)
            {
                grades[i] = 5;
                grade5++;
            }
            else if (scores[i] >= 81)
            {
                grades[i] = 4;
                grade4++;
            }
            else if (scores[i] >= 71)
                grades[i] = 3;
            else if (scores[i] >= 61)
                grades[i] = 2;
            else if (scores[i] >= 51)
                grades[i] = 1;
            else
                grades[i] = 0;

            Console.WriteLine("{0,3} Grade: {1,3}", scores[i], grades[i]);
        }

        Console.WriteLine("\nNumber of grades 5: {0}", grade5);
        Console.WriteLine("Number of grades 4: {0}", grade4);

        Console.WriteLine("\nIn total there are {0} grades of 4 and 5", grade5 + grade4);
        
        Console.ReadKey();
    }
}