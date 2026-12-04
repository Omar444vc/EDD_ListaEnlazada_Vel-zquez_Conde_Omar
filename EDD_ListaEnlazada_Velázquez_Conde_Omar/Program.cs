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
                Console.WriteLine("15. Prueba con 500,000 datos");
                Console.WriteLine("16. Salir");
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
                            var tiempo1 = DateTime.Now;
                            Stopwatch swPares = Stopwatch.StartNew();

                            MiListaEnlazada pares = lista.ObtenerPares();

                            swPares.Stop();

                            Console.WriteLine("\nLista de numeros pares:");
                            Console.WriteLine(pares);
                            var tiempo2 = DateTime.Now;
                            var restaTiempo = tiempo2 - tiempo1;

                            Console.WriteLine($"\nTiempo transcurrido:{restaTiempo.Minutes} minutos, {restaTiempo.Seconds} segundos, {restaTiempo.Milliseconds} milisegundos, {restaTiempo.Nanoseconds} nanosegundos ");
                            break;

                        case "8":
                            var tiempo3 = DateTime.Now;
                            Stopwatch swPrimos = Stopwatch.StartNew();

                            MiListaEnlazada primos = lista.ObtenerPrimos();

                            swPrimos.Stop();

                            Console.WriteLine("\nLista de numeros primos:");
                            Console.WriteLine(primos);
                            var tiempo4 = DateTime.Now;
                            var restaTiempo2 = tiempo4 - tiempo3;

                            Console.WriteLine($"\nTiempo transcurrido:{restaTiempo2.Minutes} minutos, {restaTiempo2.Seconds} segundos, {restaTiempo2.Milliseconds} milisegundos, {restaTiempo2.Nanoseconds} nanosegundos ");
                            break;

                        case "9":
                            {
                                Console.Write("Ingrese el numero que desea buscar: ");
                                int dato = LeerEntero();
                                var tiempo5 = DateTime.Now;

                                Stopwatch swBusqueda = Stopwatch.StartNew();

                                int posicion = lista.BusquedaSecuencial(dato);

                                swBusqueda.Stop();

                                if (posicion != -1)
                                    Console.WriteLine("Numero encontrado en la posicion: " + posicion);
                                else
                                    Console.WriteLine("El numero no se encuentra en la lista.");
                                var tiempo6 = DateTime.Now;
                                var restaTiempo3 = tiempo6 - tiempo5;

                                Console.WriteLine($"\nTiempo transcurrido:{restaTiempo3.Minutes} minutos, {restaTiempo3.Seconds} segundos, {restaTiempo3.Milliseconds} milisegundos, {restaTiempo3.Nanoseconds} nanosegundos ");
                                break;
                            }

                        case "10":
                            {
                                Console.Write("Ingrese el numero que desea buscar: ");
                                int dato = LeerEntero();
                                var tiempo7 = DateTime.Now;

                                long comparaciones;

                                Stopwatch swMejorada = Stopwatch.StartNew();

                                int posicion = lista.BusquedaSecuencialMejorada(dato, out comparaciones);

                                swMejorada.Stop();

                                if (posicion != -1)
                                    Console.WriteLine("Numero encontrado en la posicion: " + posicion);
                                else
                                    Console.WriteLine("El numero no se encuentra en la lista.");

                                Console.WriteLine("Comparaciones realizadas: " + comparaciones);
                                var tiempo8 = DateTime.Now;
                                var restaTiempo4 = tiempo8 - tiempo7;

                                Console.WriteLine($"\nTiempo transcurrido:{restaTiempo4.Minutes} minutos, {restaTiempo4.Seconds} segundos, {restaTiempo4.Milliseconds} milisegundos, {restaTiempo4.Nanoseconds} nanosegundos ");
                                break;
                            }

                        case "11":
                            {
                                Console.Write("Ingrese el numero que desea buscar: ");
                                int dato = LeerEntero();
                                var tiempo9 = DateTime.Now;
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
                                var tiempo10 = DateTime.Now;
                                var restaTiempo5 = tiempo10 - tiempo9;

                                Console.WriteLine($"\nTiempo transcurrido:{restaTiempo5.Minutes} minutos, {restaTiempo5.Seconds} segundos, {restaTiempo5.Milliseconds} milisegundos, {restaTiempo5.Nanoseconds} nanosegundos ");
                                break;
                            }
                        case "12":
                            EjecutarOrdenamiento(
                                "Burbuja",
                                lista,
                                lista.OrdenamientoBurbuja);
                            break;
                        case "13":
                            EjecutarOrdenamiento(
                                "Seleccion",
                                lista,
                                lista.OrdenamientoSeleccion);
                            break;
                        case "14":
                            EjecutarOrdenamiento(
                                "Insercion",
                                lista,
                                lista.OrdenamientoInsercion);
                            break;
                        case "15":
                            var tiempo13 = DateTime.Now;
                            lista.Llenar(500000, 1, 999999);
                            Console.WriteLine("Registros generados: " + lista.Cantidad);
                            Console.WriteLine(lista.ToString());
                            var tiempo14 = DateTime.Now;
                            var restaTiempo7 = tiempo14 - tiempo13;
                            Console.WriteLine($"\nTiempo transcurrido:{restaTiempo7.Minutes} minutos, {restaTiempo7.Seconds} segundos, {restaTiempo7.Milliseconds} milisegundos, {restaTiempo7.Nanoseconds} nanosegundos ");
                            Console.ReadKey();
                            var tiempo15 = DateTime.Now;
                            Stopwatch swPares2 = Stopwatch.StartNew();
                            MiListaEnlazada pares2 = lista.ObtenerPares();
                            swPares2.Stop();
                            Console.WriteLine("\nLista de numeros pares:");
                            Console.WriteLine(pares2);
                            var tiempo16 = DateTime.Now;
                            var restaTiempo8 = tiempo16 - tiempo15;
                            Console.WriteLine($"\nTiempo transcurrido:{restaTiempo8.Minutes} minutos, {restaTiempo8.Seconds} segundos, {restaTiempo8.Milliseconds} milisegundos, {restaTiempo8.Nanoseconds} nanosegundos ");
                            Console.ReadKey();
                            var tiempo17 = DateTime.Now;
                            Stopwatch swPrimos2 = Stopwatch.StartNew();
                            MiListaEnlazada primos2 = lista.ObtenerPrimos();
                            swPrimos2.Stop();
                            Console.WriteLine("\nLista de numeros primos:");
                            Console.WriteLine(primos2);
                            var tiempo18 = DateTime.Now;
                            var restaTiempo9 = tiempo18 - tiempo17;
                            Console.WriteLine($"\nTiempo transcurrido:{restaTiempo9.Minutes} minutos, {restaTiempo9.Seconds} segundos, {restaTiempo9.Milliseconds} milisegundos, {restaTiempo9.Nanoseconds} nanosegundos ");

                            Console.ReadKey();
                            EjecutarOrdenamiento("Seleccion", lista, lista.OrdenamientoBurbuja);
                            Console.ReadKey();
                            EjecutarOrdenamiento("Seleccion", lista, lista.OrdenamientoSeleccion);
                            Console.ReadKey();
                            EjecutarOrdenamiento("Seleccion", lista, lista.OrdenamientoInsercion);
                            break;
                        case "16":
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
            var tiempo11 = DateTime.Now;
            Console.WriteLine("\nLista antes de ordenar:");
            Console.WriteLine(lista);

            Stopwatch sw = Stopwatch.StartNew();

            algoritmo();

            sw.Stop();

            Console.WriteLine("\nLista despues de ordenar:");
            Console.WriteLine(lista);
            var tiempo12 = DateTime.Now;
            var restaTiempo6 = tiempo12 - tiempo11;
            Console.WriteLine($"\nTiempo transcurrido:{restaTiempo6.Minutes} minutos, {restaTiempo6.Seconds} segundos, {restaTiempo6.Milliseconds} milisegundos, {restaTiempo6.Nanoseconds} nanosegundos ");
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

    }
}