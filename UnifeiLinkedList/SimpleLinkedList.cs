using System;
using System.Collections.Generic;
using System.Text;

namespace UnifeiLinkedList
{
    public sealed class SimpleLinkedList<T>
    {
        private sealed class Node
        {
            public T Value;
            public Node? Next;
            public Node(T value) => Value = value;
        }

        private Node? _head;
        private Node? _tail;

        public int Count { get; private set; }

        #region Adicionar ao Começo da Lista
        // Adicionar ao Começo da Lista
        // Operação deve ser feita em O(1) (sem percorrer a lista)
        public void AddFirst(T value)
        {
            // Cria um novo nó
            var newNode = new Node(value);

            // Como estamos inserindo no começo da lista, a antiga cabeça passará a ser o Next do novo primeiro nó (ela se tornará o segundo nó)
            newNode.Next = _head;

            // Atualiza a referência de cabeça para apontar para o "novo primeiro nó"
            _head = newNode;

            // Se _tail for igual a NULL, significa que a lista estava vazia.
            // Nesse caso, esse novo nó passa a ser o primeiro e o último nó da lista, então vamos atualizar a referência de cauda também para 
            //  que ela aponte para ele.
            if (_tail == null)
                _tail = newNode;

            // Incrementa a quantidade de elementos na lista
            Count++;
        }
        #endregion

        #region Adicionar ao Final da Lista
        // Adicionar ao Final da Lista
        // Operação deve ser feita em O(1) (sem percorrer a lista)
        public void AddLast(T value)
        {
            // Cria um novo nó
            var newNode = new Node(value);


            if (_tail == null)
            {

                // Se _tail for igual a NULL, significa que a lista estava vazia.
                // Nesse caso, esse novo nó passa a ser o primeiro e o último nó da lista, então vamos atualizar a referência de cabeça também
                //  de forma que ambas apontem para o novo nó.
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                // O "atual último nó" vai passar a ser o penúltimo, logo, sua referência Next deve apontar para o "novo nó sendo adicionado" (que é o novo último)
                _tail.Next = newNode;

                // Atualiza a referência de cauda para passar a apontar para o novo último nó
                _tail = newNode;
            }
            Count++;
        }
        #endregion

        #region Busca de um Elemento
        // Busca de um Elemento
        // Operação deve ser feita em O(n)
        //  Retorna o índice do elemento, ou, -1 caso o elemento não seja encontrado
        public int IndexOf(T value, IEqualityComparer<T>? comparer = null)
        {
            // Comparador utilizado 
            comparer ??= EqualityComparer<T>.Default;

            int i = 0;
            var cur = _head;
            while (cur != null) // percorre a lista -> O(n)
            {
                if (comparer.Equals(cur.Value, value))
                    return i;

                cur = cur.Next;
                i++;
            }

            return -1;
        }
        #endregion

        #region Inserção em Qualquer Posição
        // Inserção na Posição N (isto é, em qualquer posição)
        // Operação deve ser feita em O(n)
        public void InsertAt(int n, T value)
        {
            // Se o índice informado para a inserção for menor/igual a zero, insere no começo da lista
            if (n <= 0) // O(1)
            {
                AddFirst(value);
                return;
            }

            // Se o índice informado para a inserção for maior/igual ao tamanho total da lista, insere no final
            if (n >= Count) // O(1)
            {
                AddLast(value);
                return;
            }

            // Para inserir um elemento na posição index devemos:
            //  1) Encontrar o elemento imediatamente anterior (posição index-1)
            var previousNode = GetNode(n - 1); // O(n)

            //  2) Agora que encontramos o elemento na pos index-1 (prev), devemos criar o novo nó de forma
            //     que novo.Next = prev.Next e, após isso, atualizar prev.Next = novo
            var newNode = new Node(value) { Next = previousNode.Next };
            previousNode.Next = newNode;

            // Incrementa a quantidade de elementos na lista
            Count++;

            // OBS: Essa operação é O(n) porque as operações aqui podem ser O(1) ou O(n) e O(n) é assintoticamente superior a O(1).
            //  Logo, podemos dizer que a operação é O(n).
        }
        #endregion

        #region Remoção em Qualquer Posição
        // Remoção na Posição N (isto é, em qualquer posição)
        // Operação deve ser feita em O(n)
        public T RemoveAt(int n)
        {
            // Se a posição informada for menor/igual a zero, remove o primeiro elemento
            if (n <= 0) // O(1)
            {
                var value = _head!.Value;
                _head = _head!.Next;

                // Se a nova referência para a cabeça é nula, significa que a lista ficou vazia
                // Nesse caso, atualizamos a cauda também
                if (_head == null)
                    _tail = null;

                // Decrementa a quantidade de elementos na lista
                Count--;

                // Retorna o valor removido
                return value;
            }

            // Se a posição informada for maior que o tamanho da lista, remove o último elemento
            if (n > Count)
                n = Count - 1;

            var previousNode = GetNode(n - 1); // O(n)
            var nodeToRemove = previousNode.Next!;

            // Atualiza o anterior.Next para o "Próximo do Próximo" (pulando o nó a ser removido)
            previousNode.Next = nodeToRemove.Next;

            // Se o nó removido for o último, então devemos atualizar a referência para a cauda
            if (nodeToRemove == _tail)
                _tail = previousNode;

            // Decrementa a quantidade de elementos na lista
            Count--;
            return nodeToRemove.Value;
        }

        // Remoção por Valor
        // Operação deve ser feita em O(n)
        public bool Remove(T value, IEqualityComparer<T>? comparer = null)
        {
            // Necessário por estarmos usando Generics (T)
            comparer ??= EqualityComparer<T>.Default;

            Node? previous = null;
            var current = _head;
            
            while (current != null) // percorre a lista: O(n)
            {
                // Se encontramos o valor...
                if (comparer.Equals(current.Value, value))
                {
                    // .. e ele for o primeiro da lista (anterior == null), devemos:
                    //  removê-lo e atualizar a referência para a cabeça (que deve ser setada para o .Next do elemento removido)
                    if (previous == null)
                    {
                        _head = current.Next;

                        // e se ele era o único elemento da lista, então agora ela fica vazia
                        if (_head == null) 
                            _tail = null;
                    }
                    else
                    {
                        // se não for o primeiro elemento, apenas atualizamos as referências
                        previous.Next = current.Next;

                        // se ele for o último elemento, atualizamos a referência para a cauda
                        if (current == _tail) 
                            _tail = previous;
                    }

                    // Decrementa o número de elementos na lista
                    Count--;

                    // sucesso na remoção
                    return true;
                }
                
                // enquanto não encontrarmos o elemento, avançamos para o próximo
                previous = current;
                current = current.Next;
            }

            // Falha na remoção, elemento não encontrado ou lista vazia
            return false;
        }
        #endregion

        #region Impressão da Lista
        // Retorna a representação textual da lista (os elementos separados por vírgula e entre colchetes)
        public override string ToString()
        {
            var sb = new StringBuilder();
            
            sb.Append('[');
            var current = _head;
            while (current != null)
            {
                sb.Append(current.Value);
                if (current.Next != null)
                    sb.Append(", ");


                current = current.Next;
            }
            sb.Append(']');

            return sb.ToString();
        }
        #endregion

        #region Busca por um nó por indície
        // Retorna o nó na posição (índice) N
        private Node GetNode(int n)
        {
            var current = _head;

            for (int i = 0; i < n; i++)
                current = current.Next!;

            return current;
        }
        #endregion
    }
}
