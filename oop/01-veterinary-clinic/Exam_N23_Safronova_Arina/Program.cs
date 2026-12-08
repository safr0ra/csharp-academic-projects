using System;
using Exam_N23_Safronova_Arina;

internal class Program
{
    static void Main(string[] args)
    {
        Animal[] animals = new Animal[3];

        animals[0] = new Dog("SQUIRRELS", "BOOTH", "WOLT", "NO");
        animals[1] = new Cat("FISH AND MICE", "APARTMENT", 9, 5);
        animals[2] = new Horse("OATS AND HAY", "BARN", 12, 120.6);

        Veterinarian vet = new Veterinarian();

        for (int i = 0; i < animals.Length; i++)
        {
            animals[i].MakeNoise();
            animals[i].Sleep();

            vet.TreatAnimal(animals[i]);

            Console.WriteLine();
        }

        Console.ReadKey();
    }
}
