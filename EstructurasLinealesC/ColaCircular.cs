
using System;

namespace EstructurasLinealesC
{
    /// <summary>
    /// Cola estatica circular que trabaja con el principio FIFO.
    /// </summary>
    class ColaCircular
    {
        private int[] datos;
        private int front;
        private int rear;
        private int cantidad;

        public ColaCircular(int capacidad)
        {
            if (capacidad < 1)
                throw new ArgumentOutOfRangeException("capacidad");

            datos = new int[capacidad];
            front = 0;
            rear = -1;
            cantidad = 0;
        }

        // Indica si la cola esta vacia.
        public bool IsEmpty()
        {
            return cantidad == 0;
        }

        // Indica si la cola esta llena.
        public bool IsFull()
        {
            return cantidad == datos.Length;
        }

        // Agrega un elemento y reutiliza posiciones.
        public bool Enqueue(int valor)
        {
            if (IsFull())
                return false;

            rear = (rear + 1) % datos.Length;
            datos[rear] = valor;
            cantidad++;

            return true;
        }

        // Retira el primer elemento de la cola.
        public bool Dequeue(out int valor)
        {
            valor = 0;

            if (IsEmpty())
                return false;

            valor = datos[front];
            front = (front + 1) % datos.Length;
            cantidad--;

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

        // Muestra los elementos en su orden logico.
        public void Mostrar()
        {
            if (IsEmpty())
            {
                Console.WriteLine("La cola circular esta vacia.");
                return;
            }

            Console.WriteLine("Cola circular (del frente hacia el final):");

            int i = 0;

            while (i < cantidad)
            {
                int posicion = (front + i) % datos.Length;

                Console.WriteLine("[" + posicion + "] " + datos[posicion]);

                i++;
            }
        }

        // Muestra los indices de la cola circular.
        public void MostrarIndices()
        {
            Console.WriteLine("front = " + front +
                " | rear = " + rear +
                " | cantidad = " + cantidad +
                " | vacia: " + IsEmpty() +
                " | llena: " + IsFull());
        }
    }
}
