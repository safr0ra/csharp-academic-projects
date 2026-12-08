using System;
using Lesson;

internal class Program
{
    private static void Main(string[] args)
    {
        Random n = new Random();
        int correct = 0;

        for (int i = 0; i <10; i++)
        {
            int a = n.Next(1, 101);
            int b = n.Next(1, 101);
            int op = n.Next(0, 2); //0- сложение, 1- вычитание
            int result;
            int answer;

            if (op == 1 && a > b)
            {
                Console.Write("{0} - {1} = ", a, b);
                result = a - b;
                answer = ConsoleInput.ReadInt();
                if (result == answer)
                {
                    Console.WriteLine("Correct!");
                    correct++;
                }
                else
                {
                    Console.WriteLine("Incorrect answer. {0} - {1} = {2}", a, b, result);
                }
                Console.WriteLine();
            }
            else if (op == 0)
            { 
                Console.Write("{0} + {1} = ", a, b);
                result = a + b;
                answer = ConsoleInput.ReadInt();
                if (result == answer)
                {
                    Console.WriteLine("Correct!");
                    correct++;
                }
                else
                {
                    Console.WriteLine("Incorrect answer. {0} + {1} = {2}", a, b, result);
                }
                Console.WriteLine();
            }
            else if (op == 1 && a <= b)
            {
                Console.Write("{0} - {1} = ", b, a);
                result = b - a;
                answer = ConsoleInput.ReadInt();
                if (result == answer)
                {
                    Console.WriteLine("Correct!");
                    correct++;
                }
                else
                {
                    Console.WriteLine("Incorrect answer. {0} - {1} = {2}", b, a, result);
                }
                Console.WriteLine();
            }
             
        }

        Console.WriteLine("You have {0} correct answers!", correct);
        /*
         * Подходящий вариант, но иррационален, т.к. слишком много if
        if ( correct == 10)
        {
            Console.Write("Your mark: 5");
        }
        else if (correct >= 8)
        {
            Console.Write("Your mark: 4");
        }
        else if (correct >= 6)
        {
            Console.Write("Your mark: 3");
        }
        else
        {
            Console.Write("Your mark: 2");
        }
        */

            switch (correct)
        {
            case 10:
                Console.WriteLine("Your mark: 5");
                break;
            case 9:
            case 8:
                Console.WriteLine("Your mark: 4");
                break;
            case 7:
            case 6:
                Console.WriteLine("Your mark: 3");
                break;
            default:
                Console.WriteLine("Your mark: 2");
                break;
        }

        Console.ReadKey();
    }
}