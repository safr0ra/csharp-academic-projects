using System;
namespace Exam_N23_Safronova_Arina
{
	public class Cat : Animal
    {
        private int life;
        public int Life
        {
            get { return life; }
            set { life = value; }
        }
        private int kitten;
        public int Kitten
        {
            get { return kitten; }
            set { kitten = value; }
        }

        public Cat(string food, string location, int life, int kitten) : base(food, location)
        {
            Kitten = kitten;
            Life = life;
        }

        public override void Eat()
        {
            Console.WriteLine("Cat eats fish and mice");
        }

        public override void MakeNoise()
        {
            Console.WriteLine("Cat meows");
        }
    }
}

