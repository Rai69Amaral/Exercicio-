

using System;

class Ponto
{
    public int X;
    public int Y;

    public Ponto(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Program
{
    static void Main()
    {
        Ponto p1 = new Ponto(5, 10);
        Ponto p2 = new Ponto(5, 10);

        Console.WriteLine(p1 == p2);

        Ponto p3 = p1;

        p3.X = 20;

        Console.WriteLine("P1: X = " + p1.X + ", Y = " + p1.Y);
        Console.WriteLine("P2: X = " + p2.X + ", Y = " + p2.Y);
        Console.WriteLine("P3: X = " + p3.X + ", Y = " + p3.Y);

        Console.WriteLine(ReferenceEquals(p1, p2));
        Console.WriteLine(ReferenceEquals(p1, p3));
    }
}
