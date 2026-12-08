using System;

namespace Lesson
{
    public static class ConsoleInput
    {
        //метод для чтения/ввода значения целого типа int 
        //с клавиатуры

        public static int ReadInt()
        {
            int N = 0;
            string str;
            bool flag;
            do
            {
                flag = true;
                Console.Write(" ");
                str = Console.ReadLine();
                try
                {
                    N = Int32.Parse(str);
                    // 2 способ  //N = Convert.ToInt32(str);
                }
                catch (Exception exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
                //} while (flag == false);
                //} while (flag != true);
            } while (!flag);

            return N;
        }

        /*
       Копируем предыдущий метод public static int ReadInt()- чтения целых значений с клавиатуры
       Вносим следующие изменения для получения метода для чтения c клавиатуры значений типа double:
       */

        // метод для чтения/ввода значений типа double с клавиатуры

        public static double ReadDouble()  //1, 2
        {
            double N = 0;  // 3 bbint => double
            string str;
            bool flag;
            do
            {
                flag = true;
                Console.Write(" ");
                str = Console.ReadLine();
                try
                {
                    N = Double.Parse(str);  //4
                    // 2 способ  // N = Convert.ToDouble(str);
                }
                catch (Exception exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
                //} while (flag == false);
                //} while (flag != true);
            } while (!flag);

            return N;
        }
    }
}
