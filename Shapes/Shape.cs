using System;
namespace Geometry
{
public abstract class Shape
{
  public abstract double Area();
   static void Main(string[] args)
   
        {
            Circle c = new Circle(5);
            Square s = new Square(4);
            Rectangle r = new Rectangle(6, 3);

            Console.WriteLine("Area of Circle : " + c.Area());
            Console.WriteLine("Area of Square : " + s.Area());
            Console.WriteLine("Area of Rectangle : " + r.Area());

            Console.Write("Enter radius of the circle: ");
            double radius = ReadDoubleFromUser();
            Circle ci = new Circle(radius);

            Console.Write("Enter side of the square: ");
            double side = ReadDoubleFromUser();
            Square sq = new Square(side);

            Console.Write("Enter length of the rectangle: ");
            double length = ReadDoubleFromUser();
            Console.Write("Enter breadth of the rectangle: ");
            double breadth = ReadDoubleFromUser();
            Rectangle re = new Rectangle(length, breadth);

            Console.WriteLine($"\nArea of Circle (user input): {ci.Area()}");
            Console.WriteLine($"Area of Square (user input): {sq.Area()}");
            Console.WriteLine($"Area of Rectangle (user input): {re.Area()}");

    Console.WriteLine("\nPress Enter to exit...");

            Console.ReadLine();
        }
         private static double ReadDoubleFromUser()
        {
            while (true)
            {
                string input = Console.ReadLine();
                if (double.TryParse(input, out double value))
                {
                    return value;
                }
                Console.Write("Invalid input. Please enter a number: ");
            }
        }

}

}
