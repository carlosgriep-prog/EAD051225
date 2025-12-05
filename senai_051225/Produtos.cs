
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ead_041225
{
    public class Produtos
    {
        public string Nome { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

public double ValorTotal()
        {
            return Preco * Quantidade;
        }

        public void Mostrar()
        {
            Console.WriteLine("Produto ");
            Console.WriteLine("Nome " + Nome);
            Console.WriteLine("Preço " + Preco.ToString("F2"));
            Console.WriteLine("Quantidade " + Quantidade);
            Console.WriteLine("valor total em estoque " + ValorTotal().ToString("F2"));


            Console.WriteLine();


        }


    }
}