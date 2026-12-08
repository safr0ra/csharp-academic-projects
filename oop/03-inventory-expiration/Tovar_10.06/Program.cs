using System;
using System.Globalization;

namespace GoodsTask
{
    class Program
    {
        static void Main(string[] args)
        {

            //*****************************************************************************************
            int n;

            while (true)
            {
                Console.Write("Введите количество товаров: ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    Console.WriteLine("Ввод завершён.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Количество не может быть пустым.");
                    continue;
                }

                if (int.TryParse(input, out n) && n > 0)
                {
                    break;
                }

                Console.WriteLine("Ошибка! Введите целое число больше 0.");
            }

            //создаем массив товаров
            Tovar[] goods = new Tovar[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\nТовар №{i + 1}");

                //тип товара
                int type;

                while (true)
                {
                    Console.Write("1 - Продукт, 2 - Партия: ");
                    string input = Console.ReadLine();

                    if (input == null)
                    {
                        Console.WriteLine("Ввод завершён.");
                        return;
                    }

                    if (int.TryParse(input, out type) && (type == 1 || type == 2))
                    {
                        break;
                    }

                    Console.WriteLine("Ошибка! Введите только 1 или 2.");
                }

                string name;

                while (true)
                {
                    Console.Write("Название: ");
                    name = Console.ReadLine();

                    if (name == null)
                    {
                        Console.WriteLine("Ввод завершён.");
                        return;
                    }

                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        break;
                    }    

                    Console.WriteLine("Название не может быть пустым.");
                }

                double price;

                while (true)
                {
                    Console.Write("Цена: ");
                    string input = Console.ReadLine();

                    if (input == null)
                    {
                        Console.WriteLine("Ввод завершён.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Цена не может быть пустой.");
                        continue;
                    }

                    if (double.TryParse(input, NumberStyles.Any,
                        CultureInfo.InvariantCulture, out price) && price >= 0)
                    {
                        break;
                    }

                    Console.WriteLine("Ошибка! Введите число, например 10.5");
                }

                DateTime productionDate;

                while (true)
                {
                    Console.Write("Дата (dd.MM.yyyy): ");
                    string input = Console.ReadLine();

                    if (input == null)
                    {
                        Console.WriteLine("Ввод завершён.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Дата не может быть пустой.");
                        continue;
                    }

                    if (DateTime.TryParseExact(
                        input,
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out productionDate))
                    {
                        if (productionDate > DateTime.Now)
                        {
                            Console.WriteLine("Дата не может быть в будущем.");
                            continue;
                        }

                        break;
                    }

                    Console.WriteLine("Ошибка! Формат: 09.06.2026");
                }

                int shelfLifeDays;

                while (true)
                {
                    Console.Write("Срок годности (в днях): ");
                    string input = Console.ReadLine();

                    if (input == null)
                    {
                        Console.WriteLine("Ввод завершён.");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Срок годности не может быть пустым.");
                        continue;
                    }

                    if (int.TryParse(input, out shelfLifeDays) && shelfLifeDays > 0)
                    {
                        break;
                    }

                    Console.WriteLine("Ошибка! Введите целое число больше 0.");
                }

                //*****************************************************************************************

                //создаем продукт
                if (type == 1)
                {
                    goods[i] = new Product(name, price, productionDate, shelfLifeDays);
                }
                else
                {
                    //для партии

                    int quantity;

                    while (true)
                    {
                        Console.Write("Количество: ");
                        string input = Console.ReadLine();

                        if (input == null)
                        {
                            Console.WriteLine("Ввод завершён.");
                            return;
                        }

                        //если ничего не ввели
                        if (string.IsNullOrWhiteSpace(input))
                        {
                            Console.WriteLine("Количество не может быть пустым.");
                            continue;
                        }

                        //не то значение
                        if (int.TryParse(input, out quantity) && quantity > 0)
                        {
                            break;
                        }

                        Console.WriteLine("Ошибка! Введите целое число больше 0.");
                    }

                    goods[i] = new Batch(name, price, quantity, productionDate, shelfLifeDays);
                }
            }



            //выводим все товары
            Console.WriteLine("\nВСЕ ТОВАРЫ");

            foreach (Tovar item in goods)
            {
                item.ShowInfo();
            }

            //просроченные товары
            Console.WriteLine("\nПРОСРОЧЕННЫЕ ТОВАРЫ");

            bool found = false;

            foreach (Tovar item in goods)
            {
                if (item.IsExpired())
                {
                    item.ShowInfo();
                    found = true;
                }
            }

            //просроченных товаров нет
            if (!found)
            {
                Console.WriteLine("Просроченных товаров нет.");
            }

            Console.ReadKey();
        }
    }

    //общий класс
    abstract class Tovar
    {
        private string name;
        private double price;
        private DateTime productionDate;
        private int shelfLifeDays;

        public string Name
        {
            get { return name; }
        }

        public double Price
        {
            get { return price; }
        }

        public DateTime ProductionDate
        {
            get { return productionDate; }
        }

        public int ShelfLifeDays
        {
            get { return shelfLifeDays; }
        }

        public Tovar(string name, double price, DateTime productionDate, int shelfLifeDays)
        {
            this.name = name;
            this.price = price;
            this.productionDate = productionDate;
            this.shelfLifeDays = shelfLifeDays;
        }

        //проверка срока годности
        public bool IsExpired()
        {
            return DateTime.Now > productionDate.AddDays(shelfLifeDays);
        }

        public abstract void ShowInfo();
    }

    //класс продукта
    class Product : Tovar
    {
        public Product(string name, double price, DateTime productionDate, int shelfLifeDays)
            : base(name, price, productionDate, shelfLifeDays)
        {

        }

        public override void ShowInfo()
        {
            Console.WriteLine("\nПродукт");
            Console.WriteLine("Название: {0}", Name);
            Console.WriteLine("Цена: {0}", Price);
            Console.WriteLine("Дата производства: {0}", ProductionDate.ToShortDateString());
            Console.WriteLine("Срок годности: {0} дней", ShelfLifeDays);

            if (IsExpired())
            {
                Console.WriteLine("Статус: Просрочен");
            }
            else
            {
                Console.WriteLine("Статус: Годен");
            }
        }
    }

    //класс партии товаров
    class Batch : Tovar
    {
        //количество товаров в партии
        private int quantity;

        public int Quantity
        {
            get { return quantity; }
        }

        public Batch(string name, double price, int quantity, DateTime productionDate, int shelfLifeDays)
            : base(name, price, productionDate, shelfLifeDays)
        {
            this.quantity = quantity;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("\nПартия");
            Console.WriteLine("Название: {0}", Name);
            Console.WriteLine("Цена: {0}", Price);
            Console.WriteLine("Количество: {0}", Quantity);
            Console.WriteLine("Дата производства: {0}", ProductionDate.ToShortDateString());
            Console.WriteLine("Срок годности: {0} дней", ShelfLifeDays);

            if (IsExpired())
            {
                Console.WriteLine("Статус: Просрочена");
            }
            else
            {
                Console.WriteLine("Статус: Годна");
            }
        }
    }
}