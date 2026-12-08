using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Rectangle rect1 = new Rectangle();

        Console.WriteLine("Прямоугольник по умолчанию:");
        Console.WriteLine(rect1);
        Console.WriteLine("Площадь = " + rect1.Area());

        Console.WriteLine();

        Rectangle rect2 = new Rectangle(10, 5);

        Console.WriteLine("Прямоугольник с параметрами:");
        Console.WriteLine(rect2);
        Console.WriteLine("Площадь = " + rect2.Area());

        Console.WriteLine();

        Rectangle rect3 = new Rectangle(100, -3);

        Console.WriteLine("Проверка ограничений:");
        Console.WriteLine(rect3);
        Console.WriteLine("Площадь = " + rect3.Area());

        Console.ReadKey();
    }
}

abstract class Figure
{
    protected double length;
    protected double width;

    public double Length
    {
        get { return length; }
    }

    public double Width
    {
        get { return width; }
    }

    //конструктор без параметров
    public Figure()
    {
        length = 1;
        width = 1;
    }

    //конструктор с параметрами
    public Figure(double length, double width)
    {
        if (length > 0)
        {
            this.length = length;
        }
        else
        {
            this.length = 1;
        }

        if (width > 0)
        {
            this.width = width;
        }
        else
        {
            this.width = 1;
        }
    }

    public abstract double Area();

    public override string ToString()
    {
        return $"Length = {length}, Width = {width}";
    }
}

class Rectangle : Figure
{
    public double Length
    {
        get
        {
            return length;
        }
        set
        {
            if (value >= 0.0 && value <= 50.0)
                length = value;
            else
                length = 1;
        }
    }

    public double Width
    {
        get
        {
            return width;
        }
        set
        {
            if (value >= 0.0 && value <= 50.0)
                width = value;
            else
                width = 1;
        }
    }

    //конструктор без параметров
    public Rectangle() : base()
    {
        length = 1;
        width = 1;
    }

    // конструктор с параметрами
    public Rectangle(double length, double width) : base()
    {
        Length = length;
        Width = width;
    }

    public override double Area()
    {
        return length * width;
    }

    //переопределение ToString()
    public override string ToString()
    {
        return $"Прямоугольник: Length = {length}, Width = {width}";
    }
}