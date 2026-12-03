using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {

        //Atributos o Campos

        private Nodo _inicio;
        private Nodo _fin;
        private int _tope;

        //Constructor

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _tope = 0;
        }

        //Propiedades

        public bool EstaVacia => _tope == 0;
        public int Cantidad => _tope;

        //Métodos 

        private Nodo ObtenerNodoEn(int posicion)
        {
            if (posicion < 0 || posicion >= _tope)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            Nodo actual = _inicio!;

            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }

            return actual;
        }
        //Métdodo 1 Agregar al final de la lista
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }

            _tope++;
        }
        //Método 2 Insertar en cualquier posición

        public void Insertar(int dato, int posicion)
        {
            if (posicion < 0 || posicion > _tope)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            Nodo nuevo = new Nodo(dato);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;

                if (_tope == 0)
                    _fin = nuevo;
            }
            else if (posicion == _tope)
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }
            else
            {
                Nodo anterior = ObtenerNodoEn(posicion - 1);

                nuevo.Siguiente = anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }

            _tope++;
        }

        //Método 3 Eliminar ´por posición
        public void Eliminar(int posicion)
        {
            if (posicion < 0 || posicion >= _tope)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;

                _tope--;

                if (_tope == 0)
                    _fin = null;

                return;
            }

            Nodo anterior = ObtenerNodoEn(posicion - 1);
            Nodo eliminado = anterior.Siguiente!;

            anterior.Siguiente = eliminado.Siguiente;

            if (eliminado == _fin)
                _fin = anterior;

            _tope--;
        }

        //Método 4 Cambiar el valor en una posición específica
        public void Cambiar(int dato, int posicion)
        {
            Nodo nodo = ObtenerNodoEn(posicion);

            nodo.Dato = dato;
        }

        //Método 5 Llenar con datos Random
        public void Llenar(int cantidad, int min, int max)
        {
            if (cantidad < 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad));

            if (min >= max)
                throw new ArgumentException(
                    "El mínimo debe ser menor que el máximo.");

            _inicio = null;
            _fin = null;
            _tope = 0;

            Random aleatorio = new Random();

            for (int i = 0; i < cantidad; i++)
            {
                int numero = aleatorio.Next(min, max);
                Agregar(numero);
            }
        }

        //Método 6 Mostrar el contenido de la lista
        public override string ToString()
        {
            if (EstaVacia)
                return "(Lista vacía)";

            StringBuilder resultado = new StringBuilder();

            Nodo? actual = _inicio;

            while (actual != null)
            {
                resultado.Append(actual.Dato);

                if (actual.Siguiente != null)
                    resultado.Append(" ");

                actual = actual.Siguiente;
            }

            return resultado.ToString();
        }
        //Funcion para calcular pares
        public bool EsPar(int num)
        {
            return num % 2 == 0;
        }

        //Función para calcular primos
        private bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;

            for (int i = 2; i * i <= numero; i++)
            {
                if (numero % i == 0)
                    return false;
            }

            return true;
        }


        //Método 7 para obtener pares

        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada listaPares = new MiListaEnlazada();

            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                {
                    listaPares.Agregar(actual.Dato);
                }

                actual = actual.Siguiente;
            }

            return listaPares;
        }

        //Método 8 para obtener primos
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada listaPrimos = new MiListaEnlazada();

            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                {
                    listaPrimos.Agregar(actual.Dato);
                }

                actual = actual.Siguiente;
            }

            return listaPrimos;
        }
        //Método 9 para buscar un elemento de manera secuencial
        public int BusquedaSecuencial(int dato)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }


        //Método 10 para buscar un elemento de manera secuencial mejorada
        public int BusquedaSecuencialMejorada(int dato, out long comparaciones)
        {
            Nodo actual = _inicio;
            int posicion = 0;

            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;

                if (actual.Dato == dato)
                {
                    return posicion;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        //Método 11 para buscar todos los elementos
        public MiListaEnlazada BuscarTodos(int dato)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();

            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == dato)
                {
                    posiciones.Agregar(posicion);
                }

                actual = actual.Siguiente;
                posicion++;
            }
            return posiciones;
        }
        // Método 12 ordenamiento por burbuja
        public void OrdenamientoBurbuja()
        {
            if (EstaVacia || _tope == 1)
                return;
            bool intercambio;
            do
            {
                intercambio = false;
                Nodo actual = _inicio;
                while (actual.Siguiente != null)
                {
                    if (actual.Dato > actual.Siguiente.Dato)
                    {
                        int temp = actual.Dato;
                        actual.Dato = actual.Siguiente.Dato;
                        actual.Siguiente.Dato = temp;
                        intercambio = true;
                    }
                    actual = actual.Siguiente;
                }
            } while (intercambio);
        }
        //Método 13 ordenamiento por selección
        public void OrdenamientoSeleccion()
        {
            if (EstaVacia || _tope == 1)
                return;
            Nodo actual = _inicio;
            while (actual != null)
            {
                Nodo minimo = actual;
                Nodo siguiente = actual.Siguiente;
                while (siguiente != null)
                {
                    if (siguiente.Dato < minimo.Dato)
                    {
                        minimo = siguiente;
                    }
                    siguiente = siguiente.Siguiente;
                }
                if (minimo != actual)
                {
                    int temp = actual.Dato;
                    actual.Dato = minimo.Dato;
                    minimo.Dato = temp;
                }
                actual = actual.Siguiente;
            }
        }
        // Método 14 ordenamiento por inserción
        public void OrdenamientoInsercion()
        {
            if (EstaVacia || _tope == 1)
                return;

            Nodo? ordenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente;

                if (ordenada == null || actual.Dato < ordenada.Dato)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo posicion = ordenada;

                    while (posicion.Siguiente != null &&
                           posicion.Siguiente.Dato <= actual.Dato)
                    {
                        posicion = posicion.Siguiente;
                    }

                    actual.Siguiente = posicion.Siguiente;
                    posicion.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = ordenada!;

            _fin = _inicio;

            while (_fin.Siguiente != null)
            {
                _fin = _fin.Siguiente;
            }
        }
    }
}