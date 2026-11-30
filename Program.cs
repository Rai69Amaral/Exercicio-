
using System;

class Rectangulo
{
    public double largura;
    public double altura;

    public Rectangulo(double largura, double altura)
    {
        this.largura = largura;
        this.altura = altura;
    }

    public double Area()
    {
        return largura * altura;
    }

    public double Perimetro()
    {
        return 2 * (largura + altura);
    }
}

class Program
{
    static void Main()
    {
        Rectangulo r1 = new Rectangulo(5, 3);
        Rectangulo r2 = new Rectangulo(8, 4);
        Rectangulo r3 = new Rectangulo(6, 6);

        Console.WriteLine("Area R1: " + r1.Area());
        Console.WriteLine("Area R2: " + r2.Area());
        Console.WriteLine("Area R3: " + r3.Area());

        Rectangulo maior = r1;

        if (r2.Area() > maior.Area())
            maior = r2;

        if (r3.Area() > maior.Area())
            maior = r3;

        Console.WriteLine("Maior area: " + maior.Area());
        Console.WriteLine("Perimetro: " + maior.Perimetro());
    }
}
;
