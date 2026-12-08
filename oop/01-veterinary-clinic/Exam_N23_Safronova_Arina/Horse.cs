using System;
namespace Exam_N23_Safronova_Arina
{
	public class Horse : Animal
	{
        private int competition;
        public int Competition
        {
            get { return competition; }
            set { competition = value; }
        }
        private double speed;
        public double Speed
        {
            get { return speed; }
            set { speed = value; }
        }


        public Horse(string food, string location, int competition, double speed) : base(food, location)
        {
            Competition = competition;
            Speed = speed;
        }

        public override void Eat()
        {
            Console.WriteLine("Horse eats oats and hay");
        }

        public override void MakeNoise()
        {
            Console.WriteLine("Horse neighs");
        }
    }
}

