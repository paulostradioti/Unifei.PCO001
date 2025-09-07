using ConsoleTools;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnifeiLinkedList;

namespace Tarefa1
{
    public class Program
    {
        private static SimpleLinkedList<int> lista = new SimpleLinkedList<int>();

        private static ConsoleMenu insertionsSubMenu;
        private static ConsoleMenu removalsSubMenu;
        private static ConsoleMenu searchesSubMenu;

        public static void Main(string[] args)
            => ShowMainMenu(args);

        private static void ShowMainMenu(string[] args)
        {
            #region Submenu de Inserções
            insertionsSubMenu = new ConsoleMenu(args, level: 1)
                .Add("Inserir no Início da Lista", () => AddFirst())
                .Add("Inserir no Final da Lista", () => AddLast())
                .Add("Inserir na Posição N da Lista", () => InsertAtN())
                .Add("Voltar", ConsoleMenu.Close)
                .Configure(config =>
                {
                    config.Selector = "--> ";
                    config.EnableFilter = false;
                    config.Title = "Operações de Inserção";
                    config.EnableWriteTitle = false;
                    config.EnableBreadcrumb = true;
                    config.WriteHeaderAction = () => { };
                    config.WriteBreadcrumbAction = titles => Console.WriteLine(string.Join(" -> ", titles));

                });
            #endregion

            #region Submenu de Remoções
            removalsSubMenu = new ConsoleMenu(args, level: 1)
                .Add("Remover da Posição N", () => RemoveAt())
                .Add("Remover por Valor", () => RemoveByValue())
                .Add("Voltar", ConsoleMenu.Close)
                .Configure(config =>
                {
                    config.Selector = "--> ";
                    config.EnableFilter = false;
                    config.Title = "Operações de Remoção";
                    config.EnableWriteTitle = false;
                    config.EnableBreadcrumb = true;
                    config.WriteHeaderAction = () => { };
                    config.WriteBreadcrumbAction = titles => Console.WriteLine(string.Join(" -> ", titles));

                });
            #endregion

            #region Menu Principal
            var menu = new ConsoleMenu(args, level: 0)
              .Add("Operações de Inserção", insertionsSubMenu.Show)
              .Add("Operações de Remoção", removalsSubMenu.Show)
              .Add("Buscar Elemento", SearchByValue)
              .Add("Imprimir Lista", PrintList)
              .Add("Sair", ConsoleMenu.Close)
              .Configure(config =>
              {
                  config.Selector = "--> ";
                  config.EnableFilter = false;
                  config.Title = "Menu Principal";
                  config.WriteHeaderAction = () => { };
                  config.EnableWriteTitle = false;
                  config.EnableBreadcrumb = true;
              });
            #endregion

            menu.Show();
        }
        
        #region Implementação das Ações do Menu para Remoção
        private static void RemoveByValue()
        {
            var promptText = new StringBuilder();
            promptText.AppendLine("REMOÇÃO POR FAVOR");
            promptText.AppendLine("Digite a valor do Elemento que deve ser Removido");
            var value = ReadValidInteger(promptText.ToString());
            if (value == null)
            {
                Console.WriteLine("Remoção Cancelada.");

                SystemPause();
                return;
            }

            lista.Remove(value.Value);

            Console.WriteLine("Valor Removido com sucesso.");
            Console.WriteLine();

            PrintList();
            removalsSubMenu.CloseMenu();
        }

        private static void RemoveAt()
        {
            var promptText = new StringBuilder();

            promptText.AppendLine("REMOÇÃO NA POSIÇÃO N");
            promptText.AppendLine("Digite a posição (índice) de onde o Elemento deve ser Removido");
            var position = ReadValidInteger(promptText.ToString());
            if (position == null)
            {
                Console.WriteLine("Remoção Cancelada.");

                SystemPause();
                return;
            }

            lista.RemoveAt(position.Value);

            Console.WriteLine("Valor Removido com sucesso.");
            Console.WriteLine();

            PrintList();
            removalsSubMenu.CloseMenu();
        }
        #endregion

        #region Implementação das Ações do Menu para Inserção
        private static void InsertAtN()
        {
            var promptText = new StringBuilder();

            promptText.AppendLine("INSERÇÃO NA POSIÇÃO N");
            promptText.AppendLine("Digite a posição (índice) onde o Elemento deve ser Inserido");
            var position = ReadValidInteger(promptText.ToString());
            if (position == null)
            {
                Console.WriteLine("Inserção Cancelada.");

                SystemPause();
                return;
            }

            var prompt = $"Agora, digite o valor do Elemento a ser Inserido na posição {position.Value}";
            var value = ReadValidInteger(prompt);
            if (value == null)
            {
                Console.WriteLine("Inserção Cancelada.");

                SystemPause();
                return;
            }

            lista.InsertAt(position.Value, value.Value);

            Console.WriteLine("Valor Inserido com sucesso.");
            Console.WriteLine();

            PrintList();
            insertionsSubMenu.CloseMenu();
        }

        private static void AddLast()
        {
            var promptText = new StringBuilder();
            promptText.AppendLine("INSERÇÃO NO FIM DA LISTA");
            promptText.AppendLine("Digite o valor do Elemento a ser Inserido");

            var value = ReadValidInteger(promptText.ToString());
            if (value == null)
            {
                Console.WriteLine("Inserção Cancelada.");
                SystemPause();

                return;
            }

            lista.AddLast(value.Value);

            Console.WriteLine("Valor Inserido com sucesso.");
            Console.WriteLine();

            PrintList();
            insertionsSubMenu.CloseMenu();
        }

        private static void AddFirst()
        {
            var promptText = new StringBuilder();
            promptText.AppendLine("INSERÇÃO NO INÍCIO DA LISTA");
            promptText.AppendLine("Digite o valor do Elemento a ser Inserido");
            var value = ReadValidInteger(promptText.ToString());
            if (value == null)
            {
                Console.WriteLine("Inserção Cancelada.");
                SystemPause();

                return;
            }

            lista.AddFirst(value.Value);

            Console.WriteLine("Valor Inserido com sucesso.");
            Console.WriteLine();

            PrintList();
            insertionsSubMenu.CloseMenu();
        }
        #endregion

        #region Busca
        private static void SearchByValue()
        {
            var promptText = new StringBuilder();
            promptText.AppendLine("BUSCA POR VALOR");
            promptText.AppendLine("Digite a valor do Elemento que deve ser Buscado");
            var value = ReadValidInteger(promptText.ToString());
            if (value == null)
            {
                Console.WriteLine("Busca Cancelada.");

                SystemPause();
                return;
            }

            var position = lista.IndexOf(value.Value);

            if (position == -1)
                Console.WriteLine("Valor Não Encontrado (Índice == -1)");
            else
                Console.WriteLine($"Valor Encontrado na Posição: {position}");

            Console.WriteLine();
            PrintList();
        }
        #endregion

        #region Métodos Autiliares
        private static int? ReadValidInteger(string promptText)
        {
            Console.WriteLine(promptText);
            Console.WriteLine("Digite SAIR para sair.");
            Console.WriteLine();

            while (true)
            {
                var input = Console.ReadLine();

                if (input.Equals("SAIR", StringComparison.OrdinalIgnoreCase))
                    return null;

                input = input.Trim();

                if (int.TryParse(input, out var value))
                    return value;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Valor inválido. Tente novamente.");
                Console.ResetColor();
            }
        }

        private static void SystemPause()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("Pressione Qualquer Tecla para Continuar");

            Console.ResetColor();
            Console.ReadKey();
        }

        private static void PrintList()
        {
            Console.WriteLine("Estado Atual da Lista:");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(lista);

            Console.ResetColor();
            SystemPause();
        }
        #endregion
    }
}
