using System;
using Exam_N23_Safronova_Arina;

namespace Exam_N23_Safronova_Arina
{
	public class Animal
	{
        private string food;
        public string Food
        {
            get { return food; }
            set { food = value; }
        }

        private string location;
        public string Location
        {
            get { return location; }
            set { location = value; }
        }

        public Animal(string food,string location)
		{
			Food = food;
			Location = location;
		}
		public virtual void MakeNoise()
		{
			Console.WriteLine("Animal makes noise");
		}

        public virtual void Eat()
        {
            Console.WriteLine("Animal eats");
        }

        public void Sleep()
        {
            Console.WriteLine("Animal sleeps");
        }
    }
}
