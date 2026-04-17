using System;

namespace GeometryExample
{

    class Cylinder
    {
        public double Radius { get; set; }
        public double Height { get; set; }
        
        private double baseArea;
        private double lateralArea;
        private double totalArea;
        private double volume;

        public void Process()
        {
            
            baseArea = Radius * Radius * Math.PI;
            lateralArea = 2 * Math.PI * Radius * Height;
            totalArea = 2 * Math.PI * Radius * (Height + Radius);
            volume = Math.PI * Radius * Radius * Height;
        }

        public void Result()
        {
            Console.WriteLine("\nCylinder Characteristics");
            Console.WriteLine($"Radius: {Radius}, Height: {Height}");
            
            Console.WriteLine($"Base: {baseArea:F2} | Lateral: {lateralArea:F2} | Total: {totalArea:F2} | Volume: {volume:F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Cylinder cy = new Cylinder();
            Console.WriteLine("Enter the dimensions of the cylinder");
            
            Console.Write("Radius: ");
            cy.Radius = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Height: ");
            cy.Height = Convert.ToDouble(Console.ReadLine());

            cy.Process();
            cy.Result();
        }
    }
}