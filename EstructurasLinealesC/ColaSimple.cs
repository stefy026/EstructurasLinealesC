
using System;

namespace EstructurasLinealesC
{
    /// <summary>
    /// Cola estatica simple que trabaja con el principio FIFO.
    /// </summary>
    class ColaSimple
    {
        private int[] datos;
        private int front;
        private int rear;

        public ColaSimple(int capacidad)
        {
            if (capacidad < 1)
                throw new ArgumentOutOfRangeException("capacidad");

            datos = new int[capacidad];
            front = 0;
            rear = -1;
        }

        // Indica si la cola esta vacia.
        public bool IsEmpty()
        {
            return front > rear;
        }

        // Indica si se alcanzo el final del arreglo.
        public bool IsFull()
        {
            return rear == datos.Length - 1;
        }

        // Agrega un elemento al final de la cola.
        public bool Enqueue(int valor)
        {
            if (IsFull())
                return false;

            rear++;
            datos[rear] = valor;
            return true;
        }

        // Retira el primer elemento de la cola.
        public bool Dequeue(out int valor)
        {
            valor = 0;

            if (IsEmpty())
                return false;

            valor = datos[front];
            front++;

            if (front > rear)
            {
                front = 0;
                rear = -1;
            }

            return true;
        }

        // Consulta el primer elemento sin retirarlo.
        public bool Peek(out int valor)
        {
            valor = 0;

            if (IsEmpty())
                return false;

            valor = datos[front];
            return true;
        }

        // Muestra los elementos de la cola.
        public void Mostrar()
        {
            if (IsEmpty())
            {
                Console.WriteLine("La cola esta vacia.");
                return;
            }

            Console.WriteLine("Cola simple (del frente hacia el final):");

            int i = front;

            while (i < rear + 1)
            {
                Console.WriteLine("[" + i + "] " + datos[i]);
                i++;
            }
        }

        // Muestra los indices de la cola.
        public void MostrarIndices()
        {
            Console.WriteLine("front = " + front +
                " | rear = " + rear +
                " | vacia: " + IsEmpty() +
                " | llena: " + IsFull());
        }
    }
}
