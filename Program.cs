using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main()
    {
        Console.Clear();

        // Variáveis e Lista
        int opcaoMenu, opcaoArquivo, novoProdutoId, Id_remoção, indexToRemove, Id_pesquisa;
        string caminhoArquivo;
        string[] valoresColuna;
        bool achou;
        List<Product> ListaFlexível = new List<Product>();

        // Seleção de Arquivos
        Console.WriteLine("Escolha o tamanho do arquivo:");
        Console.WriteLine("1 - 100 registros");
        Console.WriteLine("2 - 1000 registros");
        Console.WriteLine("3 - 10000 registros");
        Console.WriteLine("4 - 100000 registros");

        Console.Write("Opção: ");
        opcaoArquivo = int.Parse(Console.ReadLine()!);

        switch (opcaoArquivo)
        {
            case 1:
                caminhoArquivo = @"Arquivos/products-100.csv";
                break;
            case 2:
                caminhoArquivo = @"Arquivos/products-1000.csv";
                break;
            case 3:
                caminhoArquivo = @"Arquivos/products-10000.csv";
                break;
            case 4:
                caminhoArquivo = @"Arquivos/products-100000.csv";
                break;
            default:
                Console.WriteLine("Opção inválida!");
                return;
        }

        // Inserção dos Dados na Lista
        using (TextFieldParser parser = new TextFieldParser(caminhoArquivo))
        {
            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            parser.ReadLine();

            while (!parser.EndOfData)
            {
                valoresColuna = parser.ReadFields()!;

                Product produto = new()
                {
                    Id = int.Parse(valoresColuna[0]),
                    Name = valoresColuna[1],
                    Description = valoresColuna[2],
                    Brand = valoresColuna[3],
                    Category = valoresColuna[4],
                    Price = double.Parse(valoresColuna[5]),
                    Currency = valoresColuna[6],
                    Stock = double.Parse(valoresColuna[7]),
                    EAN = valoresColuna[8],
                    Color = valoresColuna[9],
                    Size = valoresColuna[10],
                    Availability = valoresColuna[11],
                    Internal_ID = int.Parse(valoresColuna[12])
                };

                ListaFlexível.Add(produto);
            }
        }

        // MENU
        do
        {
            Console.Clear();

            Console.WriteLine("0 - Sair");
            Console.WriteLine("1 - Inserir");
            Console.WriteLine("2 - Remover");
            Console.WriteLine("3 - Pesquisar");
            Console.WriteLine("4 - Mostrar Lista de Produtos");

            Console.Write("\nDigite uma opção: ");
            opcaoMenu = int.Parse(Console.ReadLine()!);

            switch (opcaoMenu)
            {
                case 0: // Sair
                    Console.Clear();

                    Console.WriteLine("Encerrando...");
                    Thread.Sleep(2000);
                    break;

                case 1: // Inserir
                    Console.Clear();

                    Console.WriteLine("\n--- NOVO PRODUTO ---");

                    novoProdutoId = 0;

                    foreach (Product produto in ListaFlexível)
                    {
                        if (produto.Id > novoProdutoId)
                        {
                            novoProdutoId = produto.Id;
                        }
                    }

                    novoProdutoId++;

                    Product product = new Product();
                    product.InserirProduto(novoProdutoId);

                    ListaFlexível.Add(product);

                    Console.WriteLine("\nProduto inserido com sucesso!");
                    Console.ReadKey();
                    break;

                case 2: // Remover
                    Console.Clear();

                    Console.WriteLine("\n--- REMOÇÃO DE PRODUTO ---");

                    Console.Write("\nDigite o ID desejado para a remoção: ");
                    Id_remoção = int.Parse(Console.ReadLine()!);

                    indexToRemove = -1; // -1 significa "NÃO ENCONTRADO"

                    for (int i = 0; i < ListaFlexível.Count; i++)
                    {
                        if (ListaFlexível[i].Id == Id_remoção)
                        {
                            indexToRemove = i;
                            Console.WriteLine($"\nO produto {ListaFlexível[i].Name} será removido...");
                            Thread.Sleep(2000);
                            break;
                        }
                    }

                    if (indexToRemove >= 0)
                    {
                        ListaFlexível.RemoveAt(indexToRemove);
                        Console.WriteLine("\nProduto removido com sucesso!");
                    }

                    else
                    {
                        Console.WriteLine("\nProduto não encontrado!");
                    }

                    Console.ReadKey();
                    break;

                case 3: // Pesquisar
                    Console.Clear();

                    Console.WriteLine("\n--- PESQUISA ---");
                    Console.Write("\nDigite o ID desejado: ");
                    Id_pesquisa = int.Parse(Console.ReadLine()!);

                    achou = false;

                    foreach (Product produto in ListaFlexível)
                    {
                        if (produto.Id == Id_pesquisa)
                        {
                            Console.WriteLine(produto);
                            achou = true;
                            break;
                        }
                    }

                    if (!achou)
                    {
                        Console.WriteLine("\nProduto não encontrado!");
                    }

                    Console.ReadKey();
                    break;

                case 4: // Mostrar Lista de Produtos
                    foreach (Product produto in ListaFlexível)
                    {
                        Console.WriteLine("\n" + produto);
                    }

                    Console.WriteLine($"\nTotal de registros: {ListaFlexível.Count}");
                    Console.ReadKey();
                    break;

                default:
                    Console.Clear();

                    Console.WriteLine("Opção inválida!");
                    Console.ReadKey();
                    break;
            }
        } while (opcaoMenu != 0);
    }
}