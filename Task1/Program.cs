using System;

public interface IShape
{
    double Area { get; set; }
    void DisplayShapeInfo();
}
public interface ICircle : IShape { }
public interface IRectangle : IShape { }
public class Circle : ICircle
{
    public double Radius { get; set; }
    public double Area { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
        Area = Math.PI * radius * radius;
    }

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Circle Info -> Radius: {Radius}, Area: {Area:F2}");
    }
}
public class Rectangle : IRectangle
{
    public double Width { get; set; }
    public double Height { get; set; }
    public double Area { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
        Area = width * height;
    }

    public void DisplayShapeInfo()
    {
        Console.WriteLine($"Rectangle Info -> Width: {Width}, Height: {Height}, Area: {Area}");
    }
}

class Program
{
    static void Main()
    {
        ICircle myCircle = new Circle(5);
        myCircle.DisplayShapeInfo();

        IRectangle myRectangle = new Rectangle(4, 6);
        myRectangle.DisplayShapeInfo();
    }
}