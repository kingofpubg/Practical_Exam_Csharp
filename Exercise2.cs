using System;

namespace AnimalManagement
{
    
    class Animal
    {
        protected double weight;
        protected string name;

        public void SetMe(double weight, string name)
        {
            this.weight = weight;
            this.name = name;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Name: {name}, Weight: {weight}");
        }
    }

    
    class Lion : Animal
    {
        public Lion(double weight, string name)
        {
           
            SetMe(weight, name);
        }
    }

    
    class Tiger : Animal
    {
        public Tiger(double weight, string name)
        {
            SetMe(weight, name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Tiger tiger = new Tiger(100, "tiger");
            tiger.Show();

            Lion lion = new Lion(200, "lion");
            lion.Show();
        }
    }
}