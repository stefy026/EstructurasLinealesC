using System;

namespace EstructurasLinealesC
{
    /// <summary>
    /// Pila estatica que trabaja con el principio LIFO.
    /// </summary>
    class Pila
    {
        private int[] datos;
        private int top;

        public Pila(int capacidad)
        {
            if (capacidad < 1)
                throw new ArgumentOutOfRangeException("capacidad");

            datos = new int[capacidad];
            top = -1;
        }

        // Indica si la pila esta vacia.
        public bool IsEmpty()
        {
            return top == -1;
        }

        // Indica si la pila esta llena.
        public bool IsFull()
        {
            return top == datos.Length - 1;
        }

        // Agrega un elemento en la cima.
        public bool Push(int valor)
        {
            if (IsFull())
                return false;

            top++;
            datos[top] = valor;
            return true;
        }

        // Retira el elemento de la cima.
        public bool Pop(out int valor)
        {
            valor = 0;

            if (IsEmpty())
                return false;

            valor = datos[top];
            top--;
            return true;
        }

        // Consulta el elemento de la cima sin retirarlo.
        public bool Peek(out int valor)
        {
            valor = 0;

            if (IsEmpty())
                return false;

            valor = datos[top];
            return true;
        }

        // Muestra los elementos de la pila.
        public void Mostrar()
        {
            if (IsEmpty())
            {
                Console.WriteLine("La pila esta vacia.");
                return;
            }

            Console.WriteLine("Pila (de la cima hacia el fondo):");

            int i = top;

            while (i > -1)
            {
                Console.WriteLine("[" + i + "] " + datos[i]);
                i--;
            }
        }

        // Muestra el estado de la pila.
        public void MostrarIndices()
        {
            Console.WriteLine("top = " + top +
                " | vacia: " + IsEmpty() +
                " | llena: " + IsFull());
        }
    }
}
