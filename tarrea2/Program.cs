namespace tarrea2
{
    using System;
    using System.Collections.Generic;

    class Program
    {
        static void Main()
        {
            int cantidad = PedirNumero("ingresa la cantidad de personas que vas a registrar: ");
            List<string> mayores = new List<string>();
            List<string> menores = new List<string>();
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\npersona #{i + 1}");

                Console.Write("nombre: ");
                string nombre = Console.ReadLine();

                int edad = PedirNumero("Edad: ");

                if (EsMayorDeEdad(edad))
                    mayores.Add($"{nombre} - {edad}");
                else
                    menores.Add($"{nombre} - {edad}");
            }
            if (mayores.Count > 0){
            Console.WriteLine("\nmayores de edad:");
            MostrarLista(mayores);
            }
            if (menores.Count > 0){
            Console.WriteLine("\nmenores de edad:");
            MostrarLista(menores);
            }
            
            Console.WriteLine("\npresiona una tecla para salir...");
            Console.ReadKey();
        }

        // fun
        static int PedirNumero(string mensaje)
        {
            int numero;
            bool valido;

            do
            {
                Console.Write(mensaje);
                valido = int.TryParse(Console.ReadLine(), out numero) && numero >= 0;

                if (!valido)
                    Console.WriteLine("valor invalido intenta nuevamente");

            } while (!valido);

            return numero;
        }

        // fun
        static bool EsMayorDeEdad(int edad)
        {
            return edad >= 18;
        }

        // pro
        static void MostrarLista(List<string> lista)
        {
            foreach (string persona in lista)
            {
                Console.WriteLine(persona);
            }
        }
    }
}



