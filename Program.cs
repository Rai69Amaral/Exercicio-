
using System;

class Produto
{
    // Atributos
    public int codigo;
    public string nome;
    public decimal preco;
    public int quantidade;

    // 1º Construtor: apenas nome
    public Produto(string nome) : this(0, nome, 0, 0)
    {
    }

    // 2º Construtor: nome e preço
    public Produto(string nome, decimal preco) : this(0, nome, preco, 0)
    {
    }

    // 3º Construtor: todos os campos
    public Produto(int codigo, string nome, decimal preco, int quantidade)
    {
        this.codigo = codigo;
        this.nome = nome;
        this.preco = preco;
        this.quantidade = quantidade;
    }

    // Método para apresentar os dados
    public void MostrarDados()
    {
        Console.WriteLine("Código: " + codigo);
        Console.WriteLine("Nome: " + nome);
        Console.WriteLine("Preço: " + preco);
        Console.WriteLine("Quantidade: " + quantidade);
        Console.WriteLine("----------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Utilizando o primeiro construtor
        Produto p1 = new Produto("Computador");

        // Utilizando o segundo construtor
        Produto p2 = new Produto("Teclado", 15000);

        // Utilizando o terceiro construtor
        Produto p3 = new Produto(3, "Rato", 5000, 10);

        // Mostrar os dados
        p1.MostrarDados();
        p2.MostrarDados();
        p3.MostrarDados();
    }
}
