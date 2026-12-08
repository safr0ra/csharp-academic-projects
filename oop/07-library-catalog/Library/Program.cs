using System;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace MyLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyConsole.StartCyrillic();

            //создаём объект библиотеки
            Library lib = new Library();
            //загружаем данные из файла library.txt
            lib.LoadFile("library.txt");

            Console.WriteLine("Программа 'Библиотека' запущена.\n");

            while (true)
            {
                //показываем меню
                int key = Menu();

                switch (key)
                {

                    case 0: //тестовые данные, вручную добавляем заранее заданные книги
                        lib.Add("M. Ben-Ari", "Programming languages", 13);
                        lib.Add("George Bernard Dantzig", "Theory and extensions", 11);
                        lib.Add("Steve Oualline", "Practical C++ programming", 3);
                        lib.Add("Larry Wall, Tom Christiansen", "Programming Perl", 2);
                        lib.Add("Jesse Liberty", "Programming C#", 9);
                        break;

                    case 1: //добавить карточку
                        Console.Write("Автор: ");
                        string author = Console.ReadLine();
                        Console.Write("Название книги: ");
                        string title = Console.ReadLine();
                        Console.Write("Количество экземпляров: ");
                        int count = ConsoleInput.ReadInt();
                        lib.Add(author, title, count);
                        break;

                    case 2: //печать каталога, вызывает метод ToString()
                        Console.WriteLine(lib);
                        break;

                    case 3: //поиск по названию
                        Console.Write("Введите название книги: ");
                        string searchTitle = Console.ReadLine();
                        Card foundCard = lib.FindTitle(searchTitle);
                        if (foundCard != null)
                        {
                            Console.WriteLine(foundCard);
                        }    
                        else
                        {
                            Console.WriteLine("Книга не найдена!");
                        }
                        break;

                    case 4: //поиск по автору
                        Console.Write("Введите автора: ");
                        string searchAuthor = Console.ReadLine();
                        var authorList = lib.FindAuthor(searchAuthor);
                        if (authorList.Count == 0)
                        {
                            Console.WriteLine("Книги данного автора не найдены.");
                        }
                        else
                        {
                            foreach (Card item in authorList)
                            {
                                Console.WriteLine(item);
                            }
                        }
                        break;

                    case 5: //количество карточек
                        Console.WriteLine($"Количество карточек в каталоге: {lib.CountCard}");
                        break;

                    case 6: //количество книг
                        Console.WriteLine($"Общее количество книг в библиотеке: {lib.TotalBooks()}");
                        break;

                    case 7: //выход
                        lib.SaveFile("library.txt");
                        Console.WriteLine("Данные сохранены в файл. До свидания!");
                        MyConsole.Pause("RUS");
                        return;
                }

                MyConsole.Pause("RUS");
            }
        }

        static int Menu()
        {
            string[] menuStr =
            {
                "0 - Добавить тестовые данные",
                "1 - Добавить карточку в каталог",
                "2 - Печать всего каталога",
                "3 - Поиск книги по названию",
                "4 - Поиск книг по автору",
                "5 - Количество карточек в каталоге",
                "6 - Количество книг в библиотеке",
                "7 - Выход из программы"
            };

            int key;
            do
            {
                Console.Clear(); //очищаем экран каждый раз перед показом меню
                Console.WriteLine("******БИБЛИОТЕЧНЫЙ КАТАЛОГ******\n");

                for (int i = 0; i < menuStr.Length; i++)
                {
                    Console.WriteLine(menuStr[i]);
                }

                Console.Write("\nВыберите пункт меню: ");
                key = ConsoleInput.ReadInt();

                if (key < 0 || key > 7)
                {
                    Console.WriteLine("Ошибка! Такого пункта меню нет.");
                    MyConsole.Pause("RUS");
                }
            } while (key < 0 || key > 7);

            return key;
        }
    }
}


namespace MyLibrary
{
    class MyConsole
    {
        /*
          по умолчанию метод будет печатать сообщение 
          на английском языке (str = "ENG").
          Если в качестве входного значения переменная str = "RUS",
          то сообщения будут печататься на русском языке
         */
        public static void Pause(string str = "ENG")
        {
            if (str == "ENG")
            {
                Console.Write("\n\nPress any key to continue...");
            }
            else if (str == "RUS")
            {
                Console.Write("" +
                    "\n\nНажми любую клавишу для продолжения...");
            }

            Console.ReadKey();
        }//end Pause()


        public static void StartCyrillic()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.GetEncoding(1251);
        }

    }
}


namespace MyLibrary
{
    class ConsoleInput
    {
        // метод для чтения/ввода значений целого типа int с клавиатуры
        public static int ReadInt()
        {
            int N = 0;
            string stroka;
            bool flag;  // true , false
            do
            {
                flag = true;
                Console.Write(" : ");
                stroka = Console.ReadLine();  // "100"

                try
                {
                    N = Int32.Parse(stroka);
                }
                catch (FormatException exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
                catch (OverflowException exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
            } while (flag == false);
            // или   // }while(!flag);  //или   // }while (flag!=true)

            return N;
        }  //end ReadInt()

        /*
       Копируем предыдущий метод public static int ReadInt()- чтения целых значений с клавиатуры
       Вносим следующие изменения для получения метода для чтения c клавиатуры значений типа double:


       */
        // метод для чтения/ввода значений типа double с клавиатуры
        public static double ReadDouble()  //  1- меняем название метода ReadInt() на ReadDouble(), 2 - тип возвращаемого значения double
        {
            double N = 0;               //  3  изменяем тип переменной int=> double
            string stroka;
            bool flag;  // true , false
            do
            {
                flag = true;
                Console.Write(" : ");
                stroka = Console.ReadLine();  // "100"

                try
                {
                    N = Double.Parse(stroka); //   4 Int32 -> Double  - последнее изменение в методе, ставим тип нужного метода Parse
                }
                catch (FormatException exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
                catch (OverflowException exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
            } while (flag == false);
            // или   // }while(!flag);  //или   // }while (flag!=true)

            return N;
        }  //end ReadDouble()

        //метод для чтения/ввода значения символа
        //с клавиатуры
        public static char ReadChar()  //!!!!  
        {
            char N = ' ';               //!!!

            string str;
            bool flag;
            flag = false;

            do
            {
                flag = true;
                Console.Write(" ");
                str = Console.ReadLine();
                try
                {
                    N = Char.Parse(str);  //!!!
                }
                catch (Exception exc)
                {
                    Console.WriteLine(exc.Message);
                    flag = false;
                }
            }//while (flag==false);*/
             // while (flag!=false);
            while (!flag);

            return N;

        }//end ReadChar
    }
}
