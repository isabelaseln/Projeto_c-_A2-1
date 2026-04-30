using System; 
using System.Collections.Generic;  

namespace ProjetoPedido{
    class Program{

        static List<Pedido> pedidos = new List<Pedido>();

        static void Main()  
        {
            int opcao;  

            do  
            {
                Console.WriteLine("\n1 - CADASTRAR PEDIDO");  
                Console.WriteLine("2 - LISTAR PEDIDOS");  
                Console.WriteLine("3 - Remover Pedido");  
                Console.WriteLine("4 - Total dos Pedidos");  
                Console.WriteLine("5 - Sair"); 

                Console.Write("Escolha: ");  
                opcao = int.Parse(Console.ReadLine());  
                       switch (opcao)
                {
                    case 1: Cadastrar(); break;
                    case 2: Listar(); break;
                    case 3: Remover(); break;
                    case 4: Total(); break;
                }

            } while (opcao != 5);
                Console.WriteLine("Você saiu!");

            static void Cadastrar(){
                Console.Write("Nome do cliente: ");
                string nome = Console.ReadLine();

                if (string.IsNullOrEmpty(nome))
                {
                    Console.WriteLine("Nome inválido!");
                    return;
                }

                Console.Write("Produto: ");
                string produto = Console.ReadLine();

                Console.Write("Preço: ");
                double preco = double.Parse(Console.ReadLine());

                if (preco < 0)
                {
                    Console.WriteLine("Preço não pode ser negativo!");
                    return;
                }

                pedidos.Add(new Pedido(nome, produto, preco));
                Console.WriteLine("Pedido cadastrado!");
            }

            static void Listar(){
                foreach (var p in pedidos)
                {
                    Console.WriteLine($"{p.NomeCliente} - {p.Produto} - R${p.Preco}");
                }
                if (pedidos.Count == 0)
                {
                    Console.WriteLine("Nenhum pedido cadastrado.");
                    return;
                }
            }

            static void Remover(){
                Console.Write("Digite o nome do cliente: ");
                string nome = Console.ReadLine();

                Pedido pedido = pedidos.Find(p => p.NomeCliente == nome);

                if (pedido != null)
                {
                    pedidos.Remove(pedido);
                    Console.WriteLine("Pedido removido!");
                }
                else
                {
                    Console.WriteLine("Pedido não encontrado!");
                }
            }

            static void Total(){
                double total = 0;

                foreach (var p in pedidos)
                {
                    total += p.Preco;
                }

                Console.WriteLine($"Total dos pedidos: R${total:F2}");
            }
        }
    
    }
        
}