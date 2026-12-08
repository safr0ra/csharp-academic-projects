using Task_Book;

internal class Program
{
    private static void Main(string[] args)
    {
        // Declare and allocate an array of Authors
        Author[] authors = new Author[3];

        authors[0] = new Author("Tan Ah Teck", "AhTeck@example.com", 's');
        authors[1] = new Author("Paul Tan", "Paul@example.com", 'm');
        authors[2] = new Author("Barry A. Burd", "Barry@example.com", 'f');

        foreach (Author author in authors)
        {
            Console.WriteLine(author);
        }

        // Declare and allocate a Book instance
        Book javaDummy = new Book("Java for Dummy", authors, 19.99, 99);
        Console.WriteLine(javaDummy); // ToString()

        Console.WriteLine();
        Console.WriteLine();
        authors[1] = new Author("Gerbert Schildt", "Paul@example.com", 'm');

        Console.WriteLine(javaDummy); // ToString()



        Console.WriteLine("\nPress any key to continue...");
        //pause - задержка экрана - пока пользователь не нажмёт любую клавишу
        Console.ReadKey();
    }
}

namespace Task_Book
{
    class Author
    {
        protected string name;
        private string email;
        private char gender;

        public Author(string name, string email, char gender)
        {
            this.name = name;
            this.email = email;
            this.gender = CheckGender(gender);
        }

        public string Name
        {
            set { this.name = value; }
            get { return name; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public char Gender
        {
            set { gender = value; }
            get { return gender; }
        }

        public override string ToString()
        {
            return String.Format($"Author: name = {name,-8}; email = {email,-15}; gender = {gender,-3}");
        }


        private char CheckGender(char gender)
        {
            if (gender == 'f' || gender == 'm')
            {
                return gender;
            }
            else
            {
                Console.WriteLine("Check gender! it should be f or m, not {0}", gender);
                return 'f';
            }

        }


    }
}


namespace Task_Book
{
    class Book
    {
        private string name;
        private Author[] authors;
        private double price;
        private int quantity;

        public Book(string name, Author[] authors, double price)
        {
            this.name = name;
            //  this.authors = authors;
            this.price = price;

            this.authors = new Author[authors.Length];
            for (int i = 0; i < authors.Length; i++)
            {

                // this.authors[i] = authors[i];
                this.authors[i] = new Author(authors[i].Name, authors[i].Email, authors[i].Gender);
                this.authors[i].Name = authors[i].Name;
                this.authors[i].Email = authors[i].Email;
                this.authors[i].Gender = authors[i].Gender;
            }

        }

        public Book(string name, Author[] authors, double price, int quantity)
        {
            this.name = name;
            // this.authors = authors;
            this.price = price;
            this.quantity = quantity;

            this.authors = new Author[authors.Length];

            for (int i = 0; i < authors.Length; i++)
            {

                this.authors[i] = authors[i];
                //this.authors[i].Name = authors[i].Name;
                //this.authors[i].Email = authors[i].Email;
                //this.authors[i].Gender = authors[i].Gender;
            }
        }


        /*
        public Book(string name, Author[] authors, double price, int quantity = 0)
        {
            this.name = name;
            this.authors = authors;
            this.price = price;
            this.quantity = quantity;
        }
        */
        public string Name { get { return name; } }

        public Author[] Authors
        {
            get
            {
                return authors;
            }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public override string ToString()
        {
            return String.Format(
                $"Book: name = {name,-8}; authors = {getAuthorsName()}; price = {price,-5}; quantity = {quantity,3}");
        }

        public string getAuthorsName()
        {
            string names = "";
            foreach (Author author in authors)
            {
                string s = author.Name;
                names += s + ", ";
            }
            return names.TrimEnd(',', ' ');
        }
    }
}
