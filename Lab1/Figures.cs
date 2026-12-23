using System;

// Класс для хранения фигуры в виде массива строк
public class Figure
{
    public string[] Rows;
    public Figure(string[] rows) { Rows = rows; }

    // Prototype: у копии свой массив строк.
    public Figure Copy()
    {
        return new Figure((string[])Rows.Clone());
    }
}

// Общий класс для всех фабрик фигур
public abstract class FigureFactory
{
    protected static Random random = new Random();
    public abstract Figure Create();
}

public class NormalFactory : FigureFactory
{
    public override Figure Create()
    {
        // Случайно выбираем одну из трех обычных фигур
        switch (random.Next(3))
        {
            case 0: return new Figure(new string[] { "XX", "XX" });
            case 1: return new Figure(new string[] { "XXX", " X " });
            default: return new Figure(new string[] { "X ", "X ", "XX" });
        }
    }
}

public class SuperFactory : FigureFactory
{
    public override Figure Create()
    {
        // Случайно выбираем одну из двух суперфигур
        if (random.Next(2) == 0)
            return new Figure(new string[] { "XXX", "XXX" });
        return new Figure(new string[] { " X ", "XXX", " X " });
    }
}