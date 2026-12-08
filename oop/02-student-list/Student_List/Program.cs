using System;
using System.Collections.Generic;

namespace StudentTask
{
    class Program
    {
        static void Main(string[] args)
        {

            //создаём список студентов (fictional demo records; not valid national IDs)
            StudentList list = new StudentList();

            list.Add(new Student("Demo1", "Student1", "50001010000", "IT", 2));
            list.Add(new Student("Demo2", "Student2", "50001020000", "Economics", 1));
            list.Add(new Student("Demo3", "Student3", "50001030000", "IT", 3));

            //вывод всех студентов
            Console.WriteLine("\nВсе студенты");
            list.PrintAll();

            Console.WriteLine("\nПоиск студента по фамилии");
            list.SearchByLastName("demo1");

            Console.ReadKey();
        }
    }

    class Person
    {
        private string lastName;
        private string firstName;
        private string personalCode;

        public string LastName
        {
            get { return lastName; }
        }

        public string FirstName
        {
            get { return firstName; }
        }

        public string PersonalCode
        {
            get { return personalCode; }
        }

        public Person(string lastName, string firstName, string personalCode)
        {
            this.lastName = lastName;
            this.firstName = firstName;

            //проверка эстонского личного кода*******************************************************
            //промпт для ChatGPT: как разделить эстонский личный номер на числа и сделать проверку?

            if (!IsValidEstonianPersonalCode(personalCode))
            {
                throw new ArgumentException("Некорректный эстонский личный код (Isikukood).");
            }

            this.personalCode = personalCode;
        }

        //обьект в строку
        public override string ToString()
        {
            return $"{lastName} {firstName}, Личный код: {personalCode}";
        }

        private bool IsValidEstonianPersonalCode(string code)
        {
            // проверка на null, пустоту и длину
            if (string.IsNullOrEmpty(code) || code.Length != 11)
            {
                return false;
            }

            //все символы должны быть цифрами
            foreach (char c in code)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            //первая цифра определяет век
            char first = code[0];
            if ("3456".IndexOf(first) == -1)
            {
                return false;
            }

            //извлечение даты рождения из кода
            int year = int.Parse(code.Substring(1, 2));
            int month = int.Parse(code.Substring(3, 2));
            int day = int.Parse(code.Substring(5, 2));

            int fullYear = (first == '3' || first == '4')
                ? 1900 + year
                : 2000 + year;

            //проверка существования даты
            if (!DateTime.TryParse($"{fullYear}-{month}-{day}", out _))
            {
                return false;
            }

            return true;
           //******************************************************************************************
        }
    }

    class Student : Person
    {
        private string faculty;
        private int course;

        public string Faculty
        {
            get { return faculty; }
        }

        public int Course
        {
            get { return course; }
        }

        public Student(string lastName, string firstName, string personalCode, string faculty, int course) : base(lastName, firstName, personalCode)
        {
            this.faculty = faculty;
            this.course = course;
        }

        public override string ToString()
        {
            return base.ToString() + $", Факультет: {Faculty}, Курс: {Course}";
        }
    }

    class StudentList
    {
        private List<Student> students;

        public StudentList()
        {
            students = new List<Student>();
        }

        public void Add(Student student)
        {
            string newLastName = student.LastName.ToUpperInvariant();

            foreach (var s in students)
            {
                //проверка на дубликат фамилии
                if (s.LastName.ToUpperInvariant() == newLastName)
                {
                    Console.WriteLine("Такая фамилия уже существует. Добавление отменено.");
                    return;
                }
            }

            students.Add(student);
        }

        public void SearchByLastName(string lastName)
        {
            string search = lastName.ToUpperInvariant();
            bool found = false;

            foreach (var s in students)
            {
                if (s.LastName.ToUpperInvariant() == search)
                {
                    Console.WriteLine(s);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Студент не найден.");
            }    
        }

        public void PrintAll()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }

            foreach (var s in students)
            {
                Console.WriteLine(s);
            }
        }
    }
}