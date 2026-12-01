
using System;

class Estudante
{
    // Variável static partilhada por todos os estudantes
    private static int contador = 2026000;

    // Membros de instância
    public string Nome;
    public int Matricula;

    // Construtor
    public Estudante(string nome)
    {
        Nome = nome;
        contador++;
        Matricula = contador;
    }

    // Método static
    public static int TotalEstudantes()
    {
        return contador - 2026000;
    }

    public void MostrarDados()
    {
        Console.WriteLine("Nome: " + Nome);
        Console.WriteLine("Matrícula: " + Matricula);
    }
}

class Program
{
    static void Main()
    {
        Estudante e1 = new Estudante("João");
        Estudante e2 = new Estudante("Maria");
        Estudante e3 = new Estudante("Pedro");

        e1.MostrarDados();
        e2.MostrarDados();
        e3.MostrarDados();

        Console.WriteLine("Total de estudantes: " +
            Estudante.TotalEstudantes());
    }
}
