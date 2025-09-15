using System;

class Animals
{
    public string Name;
    public int Age;

    public Animals(string name, int age)
    {
        Name = name;
        Age = age;
    }


    public void Speak()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }


    class Dog : Animals
    {
        public string Breed;
        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }
        public void Bark()
        {
            Console.WriteLine($"Woof! I am a {Breed} named {Name}.");
        }
    }

    class Cat : Animals
    {
        public string Color;
        public Cat(string name, int age, string color) : base(name, age)
        {
            Color = color;
        }
        public void Meow()
        {
            Console.WriteLine($"Meow! I am a {Color} cat named {Name}.");
        }
    }

    static void Main(string[] args)
    {
        Dog dog = new Dog("Buddy", 3, "Golden Retriever");
        dog.Speak();
        dog.Bark();
        Cat cat = new Cat("Whiskers", 2, "Tabby");
        cat.Speak();
        cat.Meow();
    }



}