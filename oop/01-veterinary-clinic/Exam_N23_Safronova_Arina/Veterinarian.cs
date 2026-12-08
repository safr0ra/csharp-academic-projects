using System;
using Exam_N23_Safronova_Arina;

public class Veterinarian
{
    public void TreatAnimal(Animal animal)
    {
        Console.WriteLine("==================================");
        Console.WriteLine("        ANIMAL CHECK UP           ");
        Console.WriteLine("==================================");

        Console.WriteLine("ANIMAL TYPE : {0,-15}", animal.GetType().Name.ToUpper());
        Console.WriteLine("FOOD        : {0,-15}", animal.Food.ToUpper());
        Console.WriteLine("LOCATION    : {0,-15}", animal.Location.ToUpper());
        

        if (animal is Dog dog)
        {
            Console.WriteLine("NICKNAME    : {0,-15}", dog.Nickname);
            Console.WriteLine("CASTRATION  : {0,-15}", dog.Castration);
        }

        if (animal is Cat cat)
        {
            Console.WriteLine("LIFES       : {0,-15}", cat.Life);
            Console.WriteLine("KITTENS     : {0,-15}", cat.Kitten);
        }

        if (animal is Horse horse)
        {
            Console.WriteLine("COMPETITIONS: {0,-15}", horse.Competition);
            Console.WriteLine("SPEED       : {0,-15}", horse.Speed);
        }

        Console.WriteLine("==================================");
    }
}

