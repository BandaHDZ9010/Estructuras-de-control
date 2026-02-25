using System;
using System.Collections;
using System.Collections.Generic;

namespace lista
{
    public class Nodo<T>
    {
        public T Valor { get; set; }
        internal Nodo<T>? Siguiente { get; set; }

        public Nodo(T valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    public class ListaSimple<T> : IEnumerable<T>
    {
        private Nodo<T>? _cabeza;
        private Nodo<T>? _cola;
        public int Count { get; private set; }

        public ListaSimple()
        {
            _cabeza = null;
            _cola = null;
            Count = 0;
        }

        public void Add(T valor)
        {
            var nuevo = new Nodo<T>(valor);
            if (_cabeza == null)
            {
                _cabeza = nuevo;
                _cola = nuevo;
            }
            else
            {
                _cola!.Siguiente = nuevo;
                _cola = nuevo;
            }
            Count++;
        }

        public void AddFirst(T valor)
        {
            var nuevo = new Nodo<T>(valor);
            if (_cabeza == null)
            {
                _cabeza = nuevo;
                _cola = nuevo;
            }
            else
            {
                nuevo.Siguiente = _cabeza;
                _cabeza = nuevo;
            }
            Count++;
        }

        public bool Remove(T valor)
        {
            Nodo<T>? anterior = null;
            var actual = _cabeza;
            var comparer = EqualityComparer<T>.Default;

            while (actual != null)
            {
                if (comparer.Equals(actual.Valor, valor))
                {
                    if (anterior == null)
                    {
                        _cabeza = actual.Siguiente;
                        if (_cabeza == null) _cola = null;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                        if (anterior.Siguiente == null) _cola = anterior;
                    }
                    Count--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        public bool Contains(T valor)
        {
            var actual = _cabeza;
            var comparer = EqualityComparer<T>.Default;
            while (actual != null)
            {
                if (comparer.Equals(actual.Valor, valor)) return true;
                actual = actual.Siguiente;
            }
            return false;
        }

        public void Clear()
        {
            _cabeza = null;
            _cola = null;
            Count = 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var actual = _cabeza;
            while (actual != null)
            {
                yield return actual.Valor;
                actual = actual.Siguiente;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string ToString()
        {
            if (_cabeza == null) return "Lista vacía";
            var items = new List<string>(Count);
            var actual = _cabeza;
            while (actual != null)
            {
                items.Add(actual.Valor?.ToString() ?? "null");
                actual = actual.Siguiente;
            }
            return string.Join(", ", items);
        }
    }
}
