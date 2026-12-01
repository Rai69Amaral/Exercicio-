
using System;

class ContaBancaria
{
    public string Titular;
    public int Numero;
    public decimal Saldo;

    // Construtor
    public ContaBancaria(string titular, int numero, decimal saldo)
    {
        Titular = titular;
        Numero = numero;
        Saldo = saldo;
    }

    // Metodo para depositar dinheiro
    public void Depositar(decimal valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
            Console.WriteLine("Deposito realizado com sucesso!");
        }
        else
        {
            Console.WriteLine("Valor de deposito invalido!");
        }
    }

    // Metodo para levantar dinheiro
    public void Levantar(decimal valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("Valor invalido!");
        }
        else if (valor <= Saldo)
        {
            Saldo -= valor;
            Console.WriteLine("Levantamento realizado com sucesso!");
        }
        else
        {
            Console.WriteLine("Saldo insuficiente!");
        }
    }

    // Metodo para mostrar o saldo
    public void MostrarSaldo()
    {
        Console.WriteLine("Titular: " + Titular);
        Console.WriteLine("Numero da conta: " + Numero);
        Console.WriteLine("Saldo atual: " + Saldo + " Kz");
    }
}

class Program
{
    static void Main()
    {
        // Criar uma conta bancaria
        ContaBancaria conta = new ContaBancaria(
            "Joao",
            12345,
            10000
        );

        conta.MostrarSaldo();

        // Depositar dinheiro
        Console.WriteLine("\n--- DEPOSITO ---");
        conta.Depositar(5000);

        conta.MostrarSaldo();

        // Levantar dinheiro
        Console.WriteLine("\n--- LEVANTAMENTO ---");
        conta.Levantar(3000);

        conta.MostrarSaldo();

        // Tentar levantar mais dinheiro do que existe
        Console.WriteLine("\n--- NOVO LEVANTAMENTO ---");
        conta.Levantar(20000);

        conta.MostrarSaldo();
    }
}
