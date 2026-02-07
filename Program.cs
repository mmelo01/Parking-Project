using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite o preço inicial do estacionamento:");
        int.TryParse(Console.ReadLine(), out int initialValue);

        bool isOpen = true;

        List<string> placas = new List<string>(); // ✅ fora do while

        while (isOpen)
        {
            Console.WriteLine("\n1 - Cadastrar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículos");
            Console.WriteLine("4 - Sair");

            int.TryParse(Console.ReadLine(), out int option);

            switch (option)
            {
                case 1:
                    Console.Write("Digite a placa: ");
                    string placa = Console.ReadLine();

                    placas.Add(placa);
                    Console.WriteLine("Veículo cadastrado!");
                    break;

                case 2:
                    Console.Write("Digite a placa para remover: ");
                    string remover = Console.ReadLine();

                    Console.Write("Digite a quantidade de horas estacionado: ");
                    int tempo = int.Parse(Console.ReadLine());

                    if (placas.Remove(remover))
                        Console.WriteLine("Removido com sucesso! \n Valor total: R$ " + (initialValue + tempo * 5));
                    else
                        Console.WriteLine("Placa não encontrada!");
                    break;

                case 3:
                    Console.WriteLine("\nVeículos cadastrados:");

                    if (placas.Count == 0)
                        Console.WriteLine("Nenhum veículo.");
                    else
                        foreach (var p in placas)
                            Console.WriteLine(p);

                    break;

                case 4:
                    isOpen = false;
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}
