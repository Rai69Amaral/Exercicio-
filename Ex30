using System;

class Estudante
{
    public string Nome;
    public double Nota;

    public Estudante(string nome, double nota)
    {
        Nome = nome;
        Nota = nota;
    }
}

class Disciplina
{
    public string Nome;
    public string Docente;

    private Estudante[] estudantes = new Estudante[30];
    private int quantidade = 0;

    public Disciplina(string nome, string docente)
    {
        Nome = nome;
        Docente = docente;
    }

    public bool Inscrever(Estudante e)
    {
        if (quantidade >= 30)
        {
            Console.WriteLine("Turma cheia!");
            return false;
        }

        estudantes[quantidade] = e;
        quantidade++;

        return true;
    }

    public void Listar()
    {
        Console.WriteLine("\nDisciplina: " + Nome);
        Console.WriteLine("Docente: " + Docente);

        for (int i = 0; i < quantidade; i++)
        {
            Console.WriteLine(
                estudantes[i].Nome +
                " - Nota: " + estudantes[i].Nota
            );
        }
    }

    public Estudante MelhorEstudante()
    {
        if (quantidade == 0)
            return null;

        Estudante melhor = estudantes[0];

        for (int i = 1; i < quantidade; i++)
        {
            if (estudantes[i].Nota > melhor.Nota)
            {
                melhor = estudantes[i];
            }
        }

        return melhor;
    }
}

class Program
{
    static void Main()
    {
        Disciplina d = new Disciplina(
            "Programacao",
            "Professor João"
        );

        Estudante e1 = new Estudante("Ana", 15);
        Estudante e2 = new Estudante("Carlos", 18);
        Estudante e3 = new Estudante("Maria", 17);

        d.Inscrever(e1);
        d.Inscrever(e2);
        d.Inscrever(e3);

        d.Listar();

        Estudante melhor = d.MelhorEstudante();

        if (melhor != null)
        {
            Console.WriteLine(
                "\nMelhor estudante: " + melhor.Nome
            );

            Console.WriteLine("Nota: " + melhor.Nota);
        }
    }
}
