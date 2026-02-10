using System;

namespace AnimalInheritance
{
    class Animal
    {
        private string name; // only accessible within this class
        protected string type; //accessible from derived classes
        public string color;  // accessible from any class

        public void setName(string name)
        {
            this.name = name;
        }
        public virtual string getName()
        {
            return this.name;
        }
        public void setType(string type)
        {
            this.type = type;
        }
        public virtual string getType()
        {
            return this.type;
        }
    }

    class Cat : Animal
    {
        private int age;
        public string breed { get; set; }
        protected bool chipped { get; set; }

        public int getAge()
        {
            return age;
        }

        public void setAge(int a)
        {
            age = a;
        }

        public bool getChipped()
        {
            return chipped;
        }

        public void setChipped(bool b)
        {
            chipped = b; 
        }

        public override string getName()
        {
            return base.getName();
        }

        public override string getType()
        {
            return base.getType();
        }

        public void displayInfo()
        {
            Console.WriteLine($"I am a {breed} {this.getType()} named {this.getName()}.");
            Console.WriteLine($"I am {age} years old.");
            if (chipped)
            {
                Console.WriteLine("I am chipped.");
            }
            else
            {
                Console.WriteLine("I am not chipped.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Animal a = new Animal();
            a.setName("Pancake");
            a.setType("Dog");
            a.color = "Golden";

            Console.WriteLine($"I am a {a.getType()} named {a.getName()}. My color is {a.color}.");
            linebreak();

            Cat c = new Cat();
            c.setName("Walter");
            c.setType("Cat");
            c.setAge(7);
            c.breed = "Siberian Blue";
            c.setChipped(true);
            c.displayInfo();
        }

        static void linebreak()
        {
            Console.WriteLine("--------");
        }
    }
}
