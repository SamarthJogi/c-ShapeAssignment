using System;
using Geometry;
public class Square : Shape
{
    public double Side;

    public Square (double side)
    {
        Side = side;
    }

    public override double Area()
    {
        return Side * Side;
    }
}