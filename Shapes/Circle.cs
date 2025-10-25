using System;
using Geometry;
public class Circle : Shape
{
    public double Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double Area()
    {
        return 3.14 * Radius * Radius;
    }
}