using System;

class Program
{
    static void Main()
    {
        int[] lista = new int[10];
        int opcion;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("--- MENU DE TAREAS ---");
            Console.WriteLine("1) Ver cual es el mas grande");
            Console.WriteLine("2) Posicion del par mas grande");
            Console.WriteLine("3) Posicion del primo mas grande");
            Console.WriteLine("4) Cuantos empiezan con numero primo");
            Console.WriteLine("5) Primo con mas digitos pares");
            Console.WriteLine("6) Salir");
            Console.Write("Elige una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 6) break;

            Console.WriteLine("\nEscribe los 10 numeros:");
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Numero " + (i + 1) + ": ");
                lista[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n--- RESULTADO ---");

            if (opcion == 1)
            {
                int mayor = lista[0];
                int pos = 0;
                for (int i = 1; i < 10; i++)
                {
                    if (lista[i] > mayor)
                    {
                        mayor = lista[i];
                        pos = i;
                    }
                }
                Console.WriteLine("El mas grande es el " + mayor + " y esta en la posicion " + (pos + 1));
            }
            else if (opcion == 2)
            {
                int mayorPar = -1;
                int posPar = -1;
                for (int i = 0; i < 10; i++)
                {
                    if (lista[i] % 2 == 0)
                    {
                        if (posPar == -1 || lista[i] > mayorPar)
                        {
                            mayorPar = lista[i];
                            posPar = i;
                        }
                    }
                }
                if (posPar != -1) Console.WriteLine("El par mas alto esta en la posicion: " + (posPar + 1));
                else Console.WriteLine("No pusiste ningun numero par.");
            }
            else if (opcion == 3)
            {
                int mayorPrimo = -1;
                int posPrimo = -1;
                for (int i = 0; i < 10; i++)
                {
                    int n = Math.Abs(lista[i]);
                    bool esPrimo = n >= 2;
                    for (int j = 2; j * j <= n; j++)
                    {
                        if (n % j == 0) { esPrimo = false; break; }
                    }

                    if (esPrimo)
                    {
                        if (posPrimo == -1 || lista[i] > mayorPrimo)
                        {
                            mayorPrimo = lista[i];
                            posPrimo = i;
                        }
                    }
                }
                if (posPrimo != -1) Console.WriteLine("El primo mas grande esta en la posicion: " + (posPrimo + 1));
                else Console.WriteLine("No habia primos en la lista.");
            }
            else if (opcion == 4)
            {
                int cantidad = 0;
                for (int i = 0; i < 10; i++)
                {
                    int aux = Math.Abs(lista[i]);
                    while (aux >= 10) aux = aux / 10;

                    if (aux == 2 || aux == 3 || aux == 5 || aux == 7) cantidad++;
                }
                Console.WriteLine("Encontre " + cantidad + " numeros que empiezan con primo.");
            }
            else if (opcion == 5)
            {
                int posFinal = -1;
                int masPares = -1;

                for (int i = 0; i < 10; i++)
                {
                    int num = Math.Abs(lista[i]);
                    bool primo = num >= 2;
                    for (int j = 2; j * j <= num; j++)
                    {
                        if (num % j == 0) { primo = false; break; }
                    }

                    if (primo)
                    {
                        int temporal = num;
                        int contPares = 0;
                        while (temporal > 0)
                        {
                            int digito = temporal % 10;
                            if (digito % 2 == 0) contPares++;
                            temporal = temporal / 10;
                        }
                        if (contPares > masPares)
                        {
                            masPares = contPares;
                            posFinal = i;
                        }
                    }
                }
                if (posFinal != -1) Console.WriteLine("El primo con mas digitos pares esta en la pos: " + (posFinal + 1));
                else Console.WriteLine("No se pudo calcular nada.");
            }

            Console.WriteLine("\nPresiona cualquier tecla para seguir...");
            Console.ReadKey();
        }
    }
}