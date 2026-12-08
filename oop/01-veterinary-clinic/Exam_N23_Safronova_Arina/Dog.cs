using System;
namespace Exam_N23_Safronova_Arina
{
	public class Dog : Animal
    {
		private string nickname;
        public string Nickname
        {
            get { return nickname; }
            set { nickname = value; }
        }
        private string castration;
        public string Castration
        {
            get { return castration; }
            set { castration = value; }
        }

        public Dog(string food, string location, string nickname, string castration) : base (food,location)
		{
			Nickname = nickname;
            Castration = castration;
		}

        public override void Eat()
        {
            Console.WriteLine("Dog eats squirrels");
        }

        public override void MakeNoise()
        {
            Console.WriteLine("Dog barks");
        }
    }
}

