using System.Collections.Generic;
using Ead_041225;

static void MostrarMenu()
{
    Console.WriteLine("Menu");
    Console.WriteLine("1 - Cadastrar produto");
    Console.WriteLine("2 - Mostrar produtos");
    Console.WriteLine("3 - Valor total em estoque");
    Console.WriteLine("4 - Sair");
    Console.Write("Opção: ");
}

List<Produtos> listaProdutos = new List<Produtos>();
int opcao = 0;

while (opcao != 4)
{
    MostrarMenu();
    Console.WriteLine();
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Produtos novo = new Produtos();

            Console.WriteLine("Nome do produto:");
            novo.Nome = Console.ReadLine();

            Console.WriteLine("Preço do produto:");
            novo.Preco = double.Parse(Console.ReadLine());

            Console.WriteLine("Quantidade do produto:");
            novo.Quantidade = int.Parse(Console.ReadLine());

            listaProdutos.Add(novo);

            Console.WriteLine("Produto cadastrado!\n");
            break;

        case 2:
    if (listaProdutos.Count == 0)
    {
        Console.WriteLine("Nenhum produto cadastrado.\n");
    }
    else
    {
        Console.WriteLine("Produtos cadastrados:");
        foreach (var p in listaProdutos)
        {
            p.Mostrar();
            Console.WriteLine();
        }
    }
    break;

case 3:
    if (listaProdutos.Count == 0)
    {
        Console.WriteLine("Nenhum produto cadastrado.\n");
    }
    else
    {
        double total = 0;
        foreach (var p in listaProdutos)
        {
            total += p.ValorTotal();
        }

        Console.WriteLine("Valor total em estoque: R$ " + total);
    }
    break;


        case 4:
            Console.WriteLine("Saindo...");
            break;

            Console.WriteLine("Opção inválida!");
            break;
    }
}