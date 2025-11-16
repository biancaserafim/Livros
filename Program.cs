using System;
using System.Collections.Generic;
using System.IO; 

namespace BibliotecaSimples
{
    class Program
    {
        const string NOME_ARQUIVO = "biblioteca.txt";

        static int menu()
        {
            Console.WriteLine("--- BIBLIOTECA ---");
            Console.WriteLine("1 - Cadastrar livro");
            Console.WriteLine("2 - Buscar por título");
            Console.WriteLine("3 - Listar todos");
            Console.WriteLine("4 - Listar livros por ano (mais novos que)");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");
            return int.Parse(Console.ReadLine());
        }

        static void Main(string[] args)
        {
            List<Livro> listaLivros = new List<Livro>();
            int opcao;

            carregarLivros(listaLivros); 

            do
            {
                Console.Clear(); 
                opcao = menu();

                switch (opcao)
                {
                    case 1:
                        cadastrarLivro(listaLivros);
                        break;
                    case 2:
                        buscarTitulo(listaLivros);
                        break;
                    case 3:
                        mostrarTodos(listaLivros);
                        break;
                    case 4:
                        listarNovos(listaLivros);
                        break;
                    case 0:
                        salvarLivros(listaLivros); 
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey(); 

            } while (opcao != 0);
        }

        static void carregarLivros(List<Livro> listaLivros)
        {
            if (!File.Exists(NOME_ARQUIVO))
            {
                return;
            }

            string[] linhas = File.ReadAllLines(NOME_ARQUIVO);

            foreach (string linha in linhas)
            {
                string[] dados = linha.Split(';');

                if (dados.Length == 4)
                {
                    Livro l = new Livro();
                    l.titulo = dados[0];
                    l.autor = dados[1];
                    l.ano = int.Parse(dados[2]);
                    l.prateleira = dados[3];
                    listaLivros.Add(l);
                }
            }
        }

        static void salvarLivros(List<Livro> listaLivros)
        {
            List<string> linhas = new List<string>();

            foreach (Livro l in listaLivros)
            {
                string linha = $"{l.titulo};{l.autor};{l.ano};{l.prateleira}";
                linhas.Add(linha);
            }

            File.WriteAllLines(NOME_ARQUIVO, linhas);
            Console.WriteLine("Dados salvos com sucesso em " + NOME_ARQUIVO);
        }

        static void cadastrarLivro(List<Livro> listaLivros)
        {
            Livro l = new Livro();
            Console.Write("Título: ");
            l.titulo = Console.ReadLine();
            Console.Write("Autor: ");
            l.autor = Console.ReadLine();
            Console.Write("Ano: ");
            l.ano = int.Parse(Console.ReadLine());
            Console.Write("Prateleira: ");
            l.prateleira = Console.ReadLine();
            listaLivros.Add(l);
            Console.WriteLine("Livro cadastrado!");
        }

        static void buscarTitulo(List<Livro> listaLivros)
        {
            bool encontrou = false;
            Console.Write("Digite o título para busca: ");
            string titulo = Console.ReadLine();

            foreach (Livro l in listaLivros)
            {
                if (l.titulo.ToUpper().Contains(titulo.ToUpper()))
                {
                    Console.WriteLine("----------------------");
                    Console.WriteLine("Título: " + l.titulo);
                    Console.WriteLine("Prateleira: " + l.prateleira);
                    encontrou = true;
                }
            }
            if (!encontrou) Console.WriteLine("Não encontrado");
        }

        static void mostrarTodos(List<Livro> listaLivros)
        {
            if (listaLivros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado.");
                return;
            }
            foreach (Livro l in listaLivros)
            {
                Console.WriteLine("----------------------");
                Console.WriteLine("Título: " + l.titulo);
                Console.WriteLine("Autor: " + l.autor);
                Console.WriteLine("Ano: " + l.ano);
                Console.WriteLine("Prateleira: " + l.prateleira);
            }
        }

        static void listarNovos(List<Livro> listaLivros)
        {
            bool mostrou = false;
            Console.Write("Digite o ano: ");
            int anoBusca = int.Parse(Console.ReadLine());

            foreach (Livro l in listaLivros)
            {
                if (l.ano > anoBusca)
                {
                    Console.WriteLine("----------------------");
                    Console.WriteLine("Título: " + l.titulo);
                    Console.WriteLine("Autor: " + l.autor);
                    Console.WriteLine("Ano: " + l.ano);
                    Console.WriteLine("Prateleira: " + l.prateleira);
                    mostrou = true;
                }
            }
            if (!mostrou) Console.WriteLine("Nenhum encontrado.");
        }
    }
}