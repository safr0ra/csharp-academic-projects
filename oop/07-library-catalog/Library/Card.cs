using System;

namespace MyLibrary
{
    class Card : IComparable
    {
        private string book_title;
        public string Title //только для чтения
        {
            get { return book_title; }
        }


        private string author_name;
        public string Author
        {
            get { return author_name; }
        }


        private int book_count;
        public int BookCount
        {
            get { return book_count; }
        }

        //вызывается при создании нового объекта Card
        public Card(string author_name = "UNKNOWN", string book_title = "UNKNOWN", int book_count = 0)
        {
            SetFields(author_name, book_title, book_count);
        }


        //проверка и нормализация данных
        public void SetFields(string author_name, string book_title, int book_count)
        {
            this.author_name = author_name.ToUpper();
            this.book_title = book_title.ToUpper();

            if (book_count >= 0)
            {
                this.book_count = book_count;
            }
            else
            {
                Console.WriteLine($"Ошибка: количество книг не может быть отрицательным ({book_count})");
            }
        }

        public override string ToString()
        {
            return String.Format("{0,-35} {1,-35} {2,5}",
                author_name, book_title, book_count);
        }

        public int CompareTo(object? obj)
        {
            if (obj == null) return 1; //если сравнивать не с чем, то текущий объект больше
            {
                Card other = obj as Card;
                return author_name.CompareTo(other.author_name);
            }
        }

        //проверка на полное совпадение карточки
        public bool IsSame(Card other)
        {
            if (other == null) return false;
            {
                return this.author_name == other.author_name && this.book_title == other.book_title;
            }
        }
    }
}