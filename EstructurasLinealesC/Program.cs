using System;

namespace EstructurasLinealesC
{
    class Program
    {
        static void Main(string[] args)
        {
            const int capacidad = 5;

            Pila pila = new Pila(capacidad);
            ColaSimple colaSimple = new ColaSimple(capacidad);
            ColaCircular colaCircular = new ColaCircular(capacidad);

            int opcion = 0;

            while (opcion != 4)
            {
                Console.WriteLine();
                Console.WriteLine("===== ESTRUCTURAS LINEALES =====");
                Console.WriteLine("1. Pila");
                Console.WriteLine("2. Cola simple");
                Console.WriteLine("3. Cola circular");
                Console.WriteLine("4. Salir");

                opcion = LeerEntero("Elige una opcion: ");

                switch (opcion)
                {
                    case 1:
                        MenuPila(pila);
                        break;

                    case 2:
                        MenuColaSimple(colaSimple);
                        break;

                    case 3:
                        MenuColaCircular(colaCircular);
                        break;

                    case 4:
                        Console.WriteLine("Hasta luego.");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
        }

        // Lee un numero entero y valida la entrada.
        static int LeerEntero(string mensaje)
        {
            int numero;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.WriteLine("Entrada invalida. Escribe un numero entero.");
                Console.Write(mensaje);
            }

            return numero;
        }

        // Menu de operaciones de la pila.
        static void MenuPila(Pila pila)
        {
            int opcion = 0;

            while (opcion != 6)
            {
                Console.WriteLine();
                Console.WriteLine("--- PILA ---");
                Console.WriteLine("1. Push (insertar)");
                Console.WriteLine("2. Pop (retirar)");
                Console.WriteLine("3. Peek (consultar la cima)");
                Console.WriteLine("4. Mostrar elementos");
                Console.WriteLine("5. Ver estado e indices");
                Console.WriteLine("6. Volver");

                opcion = LeerEntero("Elige una opcion: ");

                int valor;

                switch (opcion)
                {
                    case 1:
                        valor = LeerEntero("Numero a insertar: ");

                        if (pila.Push(valor))
                            Console.WriteLine("Se inserto " + valor + ".");
                        else
                            Console.WriteLine("La pila esta llena.");

                        break;

                    case 2:
                        if (pila.Pop(out valor))
                            Console.WriteLine("Se retiro " + valor + ".");
                        else
                            Console.WriteLine("La pila esta vacia.");

                        break;

                    case 3:
                        if (pila.Peek(out valor))
                            Console.WriteLine("Elemento en la cima: " + valor);
                        else
                            Console.WriteLine("La pila esta vacia.");

                        break;

                    case 4:
                        pila.Mostrar();
                        break;

                    case 5:
                        pila.MostrarIndices();
                        break;

                    case 6:
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
        }

        // Menu de operaciones de la cola simple.
        static void MenuColaSimple(ColaSimple cola)
        {
            int opcion = 0;

            while (opcion != 6)
            {
                Console.WriteLine();
                Console.WriteLine("--- COLA SIMPLE ---");
                Console.WriteLine("1. Enqueue (insertar)");
                Console.WriteLine("2. Dequeue (retirar)");
                Console.WriteLine("3. Peek (consultar el frente)");
                Console.WriteLine("4. Mostrar elementos");
                Console.WriteLine("5. Ver estado e indices");
                Console.WriteLine("6. Volver");

                opcion = LeerEntero("Elige una opcion: ");

                int valor;

                switch (opcion)
                {
                    case 1:
                        valor = LeerEntero("Numero a insertar: ");

                        if (cola.Enqueue(valor))
                            Console.WriteLine("Se inserto " + valor + ".");
                        else
                            Console.WriteLine("La cola simple esta llena.");

                        break;

                    case 2:
                        if (cola.Dequeue(out valor))
                            Console.WriteLine("Se retiro " + valor + ".");
                        else
                            Console.WriteLine("La cola esta vacia.");

                        break;

                    case 3:
                        if (cola.Peek(out valor))
                            Console.WriteLine("Elemento al frente: " + valor);
                        else
                            Console.WriteLine("La cola esta vacia.");

                        break;

                    case 4:
                        cola.Mostrar();
                        break;

                    case 5:
                        cola.MostrarIndices();
                        break;

                    case 6:
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
        }

        // Menu de operaciones de la cola circular.
        static void MenuColaCircular(ColaCircular cola)
        {
            int opcion = 0;

            while (opcion != 6)
            {
                Console.WriteLine();
                Console.WriteLine("--- COLA CIRCULAR ---");
                Console.WriteLine("1. Enqueue (insertar)");
                Console.WriteLine("2. Dequeue (retirar)");
                Console.WriteLine("3. Peek (consultar el frente)");
                Console.WriteLine("4. Mostrar elementos");
                Console.WriteLine("5. Ver estado e indices");
                Console.WriteLine("6. Volver");

                opcion = LeerEntero("Elige una opcion: ");

                int valor;

                switch (opcion)
                {
                    case 1:
                        valor = LeerEntero("Numero a insertar: ");

                        if (cola.Enqueue(valor))
                            Console.WriteLine("Se inserto " + valor + ".");
                        else
                            Console.WriteLine("La cola circular esta llena.");

                        break;

                    case 2:
                        if (cola.Dequeue(out valor))
                            Console.WriteLine("Se retiro " + valor + ".");
                        else
                            Console.WriteLine("La cola circular esta vacia.");

                        break;

                    case 3:
                        if (cola.Peek(out valor))
                            Console.WriteLine("Elemento al frente: " + valor);
                        else
                            Console.WriteLine("La cola circular esta vacia.");

                        break;

                    case 4:
                        cola.Mostrar();
                        break;

                    case 5:
                        cola.MostrarIndices();
                        break;

                    case 6:
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
        }
    }
}
