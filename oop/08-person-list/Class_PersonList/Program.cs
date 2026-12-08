using System;
using System.Collections.Generic;
using System.Text;
using Application;
using ClassPerson;

internal class Program
{
    private static void Main(string[] args)
    {
        /* Вариант только для чтения
        PersonList list = new PersonList();
        //Создаём новый список (реальный обьект)

        Person p1 = new Person("Demo", "One", "12345");
        Person p2 = new Person("Demo", "Two", "54321");
        Person p3 = new Person("Demo", "Three", "99999");

        //Добавление в список
        list.AddPerson(p1);
        list.AddPerson(p2);
        list.AddPerson(p3);

        //Попытка добавить дубликат (Другое имя, но тот же личный код) Происходит метод bool
        list.AddPerson(new Person("Test", "Two", "54321"));

        Console.WriteLine();

        list.PrintAll();

        Console.WriteLine();
        Console.WriteLine(list);
        //Печатается количество человек в списке

        Console.WriteLine();

        //Удаление по фамилии
        list.RemoveByLastName("Two");

        Console.WriteLine();

        //Повторная печать
        list.PrintAll();

        Console.ReadKey();
        */

        PersonList list = new PersonList();

        while (true)
        {
            Console.WriteLine("\nMENU:");
            Console.WriteLine("1 - Add person");
            Console.WriteLine("2 - Show all");
            Console.WriteLine("3 - Remove by last name");
            Console.WriteLine("4 - Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Last name: ");
                string lastName = Console.ReadLine();

                Console.Write("ID: ");
                string id = Console.ReadLine();

                Person p = new Person(name, lastName, id);
                list.AddPerson(p);
                Console.ReadKey();
            }
            else if (choice == "2")
            {
                list.PrintAll();
                Console.ReadKey();
            }
            else if (choice == "3")
            {
                Console.Write("Enter last name: ");
                string lastName = Console.ReadLine();

                list.RemoveByLastName(lastName);
                Console.ReadKey();
            }
            else if (choice == "4")
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid option");
            }
        }


    }
}


namespace ClassPerson
{
    class Person
    {
        string firstName;
        string lastName;
        string idKod;

        public string FirstName
        {
            get { return firstName; }
        }
        //Использовать get чтобы не было возможности вносить изменения
        public string LastName
        {
            get { return lastName; }
        }
        public string IdKod
        {
            get { return idKod; }
        }

        public Person(string firstName, string lastName, string idKod)
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.idKod = idKod;
        }

        public override string ToString()
            //Чтобы обьект стал строкой
        {
            return String.Format("{0,-10} {1,-20} ID:{2,-11} ", firstName, lastName, idKod);
        }
        //String.Format для форматирования. "{0,-10} {1,-20} ID:{2,-11} " условия форматирования

    }
}



namespace Application
{
    class PersonList
    {
        private List<Person> persons;
        //Список объектов Person

        public PersonList()
        //ВНУТРИ каждого объекта PersonList есть свой список persons
        {
            persons = new List<Person>();
        }

        public void AddPerson(Person p)
        //void метод ничего не возвращает, только делает действие
        //Добавляем людей по проверке личного номера
        {
            bool exists = false;
            //Предполагается, что определённого человека ещё нет

            foreach (Person person in persons)
            {
                if (person.IdKod == p.IdKod)
                {
                    exists = true;
                    break;
                }
                //Такой человек уже существует. Выходим из проверки
            }

            if (!exists)
            {
                persons.Add(p);
            }
            else
            {
                Console.WriteLine("This person is already in the list");

            }
        }

        public void RemoveByLastName(string lastName)
        {
            for (int i = 0; i < persons.Count; i++)
            {
                if (persons[i].LastName.ToUpper() == lastName.ToUpper())
                //persons[i].LastName фамилия текущего человека
                //ToUpper чтобы сравнение было не чувствительно к регистру (одна и та же фамилия разнцым шрифтом читается одинаково). переводит в ВЕРХНИЙ РЕГИСТР
                {
                    persons.RemoveAt(i);
                    Console.WriteLine("Person deleted");
                    return;
                }
            }
            Console.WriteLine("Person not found");
        }
        /*
        !!!!!Задать вопрос. Как сделать так, чтобы убирались все одинаковые фамилии, а не только первая попавшаяся
        */
     


        public void PrintAll()
        {
            if (persons.Count == 0)
            {
                Console.WriteLine("List is empty");
                return;
            }

            foreach (Person p in persons)
            {
                Console.WriteLine(p);
            }
        }

        public int CountPerson
        {
            get { return persons.Count; }
        }


        public override string ToString()
        {
            return "Count of persons: " + CountPerson;
            //Можно так: return $"Count of persons: {persons.Count}";
        }

    }
}

