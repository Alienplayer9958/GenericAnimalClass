using System;
namespace GenericAnimalClass
{
    public class Animal <T>
    {
        public T data;
        public Animal(T data)
        {
            this.data = data;
        }
        public T getAnimal()
        {
            return data;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Animal<string> animalName = new Animal<string>("Generic Animal");
            Animal<string> animalHabitat = new Animal<string>("Generic Habitat");
            Animal<Boolean> endangered = new Animal<Boolean>(false);
            Animal<Boolean> extinct = new Animal<Boolean>(false);
            Animal<int> lifeSpan = new Animal<int>(20);

            Console.WriteLine("Animal Name: " + animalName.getAnimal());
            Console.WriteLine("Animal Habitat: " + animalHabitat.getAnimal());
            Console.WriteLine("Animal Endangered? " + endangered.getAnimal());
            Console.WriteLine("Animal Extinct? " + extinct.getAnimal());
            Console.WriteLine("Animal Lifespan: " + lifeSpan.getAnimal());
        }
    }
}