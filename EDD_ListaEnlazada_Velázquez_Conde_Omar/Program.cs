using System;
using ListaEnlazada.Logica;
using System.Diagnostics;

namespace ListaEnlazada.UI.Consola
{
    public class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            bool salir = false;

            while (!salir)
            {

                Console.WriteLine("======= MENU LISTA ENLAZADA =======");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar Lista");
                Console.WriteLine("6. Llenar Aleatoriamente");
                Console.WriteLine("7. Obtener Pares");
                Console.WriteLine("8. Obtener Primos");
                Console.WriteLine("9. Salir");
                Console.WriteLine("===================================");

                Console.Write("\nSelecciona una opcion: ");

                string opcion = Console.ReadLine() ?? "";

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            Console.Write("Ingresa el valor: ");
                            int valor = LeerEntero();

                            lista.Agregar(valor);

                            Console.WriteLine("Elemento agregado correctamente.");
                            break;

                        case "2":
                            Console.Write("Ingresa el valor: ");
                            int valorInsertar = LeerEntero();

                            Console.Write("Ingresa la posicion: ");
                            int posicionInsertar = LeerEntero();

                            lista.Insertar(valorInsertar, posicionInsertar);

                            Console.WriteLine("Elemento insertado correctamente.");
                            break;

                        case "3":
                            Console.Write("Ingresa la posicion a eliminar: ");
                            int posicionEliminar = LeerEntero();

                            lista.Eliminar(posicionEliminar);

                            Console.WriteLine("Elemento eliminado correctamente.");
                            break;

                        case "4":
                            Console.Write("Ingresa la posicion a modificar: ");
                            int posicionCambiar = LeerEntero();

                            Console.Write("Ingresa el nuevo valor: ");
                            int nuevoValor = LeerEntero();

                            lista.Cambiar(nuevoValor, posicionCambiar);

                            Console.WriteLine("Elemento modificado correctamente.");
                            break;

                        case "5":
                            Console.WriteLine("\n======= CONTENIDO DE LA LISTA =======");

                            Console.WriteLine(lista.ToString());

                            Console.WriteLine("\nCantidad de elementos: " + lista.Cantidad);
                            break;

                        case "6":
                            Console.Write("Cantidad de numeros a generar: ");
                            int cantidad = LeerEntero();

                            Console.Write("Valor minimo: ");
                            int minimo = LeerEntero();

                            Console.Write("Valor maximo: ");
                            int maximo = LeerEntero();

                            lista.Llenar(cantidad, minimo, maximo);

                            Console.WriteLine("\nLista generada correctamente.");
                            Console.WriteLine("Registros generados: " + lista.Cantidad);


                            break;

                        case "7":
                            Stopwatch swPares = Stopwatch.StartNew();

                            MiListaEnlazada pares = lista.ObtenerPares();

                            swPares.Stop();

                            Console.WriteLine("\nLista de numeros pares:");
                            Console.WriteLine(pares);

                            MostrarTiempo(swPares.Elapsed);
                            break;

                        case "8":
                            Stopwatch swPrimos = Stopwatch.StartNew();

                            MiListaEnlazada primos = lista.ObtenerPrimos();

                            swPrimos.Stop();

                            Console.WriteLine("\nLista de numeros primos:");
                            Console.WriteLine(primos);

                            MostrarTiempo(swPrimos.Elapsed);
                            break;

                        case "9":
                            salir = true;
                            Console.WriteLine("Goodbye =)");
                            break;

                        default:
                            Console.WriteLine("Opcion no valida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nError: " + ex.Message);
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresiona una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static int LeerEntero()
        {
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Ingresa un numero entero valido: ");
            }

            return numero;
        }

        static void MostrarTiempo(TimeSpan tiempo)
        {
            double nanosegundos =
                tiempo.TotalMilliseconds * 1000000;

            Console.WriteLine("\n===== TIEMPO DE EJECUCION =====");

            Console.WriteLine(
                $"Minutos: {tiempo.TotalMinutes:F6}");

            Console.WriteLine(
                $"Segundos: {tiempo.TotalSeconds:F6}");

            Console.WriteLine(
                $"Milisegundos: {tiempo.TotalMilliseconds:F6}");

            Console.WriteLine(
                $"Nanosegundos estimados: {nanosegundos:F0}");

            Console.WriteLine("===============================");
        }
    }
}