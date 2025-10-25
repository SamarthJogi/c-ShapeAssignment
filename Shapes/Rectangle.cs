using System;
using Geometry;
public class Rectangle : Shape
{
    public double Length,Breadth;

    public Rectangle (double length, double breadth)
    {
        Length = length;
        Breadth = breadth;
    }

    public override double Area()
    {
        return Length*Breadth;
    }
}