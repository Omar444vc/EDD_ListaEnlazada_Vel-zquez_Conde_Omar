using ListaEnlazada.Logica;
using System;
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
                Console.WriteLine("9. Busqueda Secuencial");
                Console.WriteLine("10. Busqueda Secuencial Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento Burbuja");
                Console.WriteLine("13. Ordenamiento Seleccion");
                Console.WriteLine("14. Ordenamiento Insercion");
                Console.WriteLine("15. Salir");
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
                            {
                                Console.Write("Ingrese el numero que desea buscar: ");
                                int dato = LeerEntero();

                                Stopwatch swBusqueda = Stopwatch.StartNew();

                                int posicion = lista.BusquedaSecuencial(dato);

                                swBusqueda.Stop();

                                if (posicion != -1)
                                    Console.WriteLine("Numero encontrado en la posicion: " + posicion);
                                else
                                    Console.WriteLine("El numero no se encuentra en la lista.");

                                MostrarTiempo(swBusqueda.Elapsed);
                                break;
                            }

                        case "10":
                            {
                                Console.Write("Ingrese el numero que desea buscar: ");
                                int dato = LeerEntero();

                                long comparaciones;

                                Stopwatch swMejorada = Stopwatch.StartNew();

                                int posicion = lista.BusquedaSecuencialMejorada(dato, out comparaciones);

                                swMejorada.Stop();

                                if (posicion != -1)
                                    Console.WriteLine("Numero encontrado en la posicion: " + posicion);
                                else
                                    Console.WriteLine("El numero no se encuentra en la lista.");

                                Console.WriteLine("Comparaciones realizadas: " + comparaciones);

                                MostrarTiempo(swMejorada.Elapsed);
                                break;
                            }

                        case "11":
                            {
                                Console.Write("Ingrese el numero que desea buscar: ");
                                int dato = LeerEntero();

                                Stopwatch swTodos = Stopwatch.StartNew();

                                MiListaEnlazada posiciones = lista.BuscarTodos(dato);

                                swTodos.Stop();

                                if (posiciones.EstaVacia)
                                    Console.WriteLine("No se encontraron coincidencias.");
                                else
                                {
                                    Console.WriteLine("Posiciones donde se encontro el numero:");
                                    Console.WriteLine(posiciones);
                                }

                                MostrarTiempo(swTodos.Elapsed);
                                break;
                            }
                        case "12":
                            EjecutarOrdenamiento(
                                "Burbuja",
                                lista,
                                lista.OrdenamientoBurbuja);
                            break;

                        // Commit 5: Ordenamiento por Seleccion
                        case "13":
                            EjecutarOrdenamiento(
                                "Seleccion",
                                lista,
                                lista.OrdenamientoSeleccion);
                            break;

                        // Commit 5: Ordenamiento por Insercion
                        case "14":
                            EjecutarOrdenamiento(
                                "Insercion",
                                lista,
                                lista.OrdenamientoInsercion);
                            break;

                        case "15":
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
        static void EjecutarOrdenamiento(
            string nombre,
            MiListaEnlazada lista,
            Action algoritmo)
        {
            Console.WriteLine("\n===== ORDENAMIENTO " + nombre + " =====");

            Console.WriteLine("\nLista antes de ordenar:");
            Console.WriteLine(lista);

            Stopwatch sw = Stopwatch.StartNew();

            algoritmo();

            sw.Stop();

            Console.WriteLine("\nLista despues de ordenar:");
            Console.WriteLine(lista);

            MostrarTiempo(sw.Elapsed);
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
            Console.Write($"Minutos: {tiempo.TotalMinutes:F6}, Segundos: {tiempo.TotalSeconds:F6}, Milisegundos: {tiempo.TotalMilliseconds:F6}, Nanosegundos: {nanosegundos:F0}");
            Console.WriteLine("\n===============================");
        }
    }
}