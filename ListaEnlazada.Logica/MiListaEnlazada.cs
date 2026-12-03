using System;
using System.Text;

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

        //Funcion para par
        public bool EsPar(int num)
        {
            return num % 2 == 0;
        }

        //Función para primo 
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


        //Metodo para pares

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

        //metodo para primos 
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

        //Busqueda Secuencial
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


        //Busqueda Secuencial Mejorada 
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

        //Buscar todos 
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
    }
}