using System;
using System.Collections.Generic;
using System.IO;

namespace MyLibrary
{
    class Library
    {
        private List<Card> list; //список всех книг
        public int CountCard //количество карточек
        {
            get { return list.Count; }
        }

        public Library()
        {
            list = new List<Card>();
        }

        //lобавление с проверкой на дубликат
        public bool Add(Card newCard)
        {
            foreach (Card card in list)
            {
                if (card.IsSame(newCard))
                {
                    Console.WriteLine("Такая карточка уже существует!");
                    return false;
                }
            }

            list.Add(newCard);
            return true;
        }

        public void Add(string author, string title, int number)
        {
            Card card = new Card(author, title, number);
            Add(card);
        }

        public List<Card> FindAuthor(string author)
        {
            List<Card> result = new List<Card>();
            string upperAuthor = author.ToUpper();

            foreach (Card card in list)
            {
                if (card.Author.Contains(upperAuthor))
                {
                    result.Add(card);
                }
            }
            return result;
        }

        public Card FindTitle(string title)
        {
            string upperTitle = title.ToUpper();
            foreach (Card card in list)
            {
                if (card.Title == upperTitle)
                {
                    return card;
                }
            }
            return null;
        }

        //общее количество книг
        public int TotalBooks()
        {
            int total = 0;
            foreach (Card card in list)
            {
                total += card.BookCount;
            }
            return total;
        }

        public void SortByAuthor()
        {
            list.Sort();
        }

        public void SaveFile(string fileName)
        {
            SortByAuthor(); //сортируем перед сохранением

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (Card card in list)
                {
                    writer.WriteLine($"{card.Author};{card.Title};{card.BookCount}");
                }
            }
        }

        public void LoadFile(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return;
            }

            list.Clear();
            using (StreamReader reader = new StreamReader(fileName))
            {
                while (!reader.EndOfStream) //читаем построчно
                {
                    string line = reader.ReadLine();
                    string[] data = line.Split(';');
                    if (data.Length == 3)
                    {
                        string author = data[0];
                        string title = data[1];
                        int count = int.Parse(data[2]);
                        list.Add(new Card(author, title, count));
                    }
                }
            }
        }

        public override string ToString()
        {
            string str = "";
            foreach (Card card in list) //собираем все карточки в строку
            {
                str += card + "\n";
            }
            return str;
        }
    }
}