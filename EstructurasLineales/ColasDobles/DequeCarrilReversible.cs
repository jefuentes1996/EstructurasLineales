using System;

namespace EstructurasLineales.ColasDobles
{
    public class DequeCarrilReversible
    {
        private NodoDeque? inicio;
        private NodoDeque? fin;

        public DequeCarrilReversible()
        {
            inicio = null;
            fin = null;
        }

        public void InsertFront(string vehiculo)
        {
            NodoDeque nuevo = new NodoDeque(vehiculo);

            if (inicio == null)
            {
                inicio = fin = nuevo;
            }
            else
            {
                nuevo.Siguiente = inicio;
                inicio.Anterior = nuevo;
                inicio = nuevo;
            }
        }

        public void InsertRear(string vehiculo)
        {
            NodoDeque nuevo = new NodoDeque(vehiculo);

            if (fin == null)
            {
                inicio = fin = nuevo;
            }
            else
            {
                fin.Siguiente = nuevo;
                nuevo.Anterior = fin;
                fin = nuevo;
            }
        }

        public string DeleteFront()
        {
            if (inicio == null)
                return "No hay vehículos.";

            string vehiculo = inicio.Dato;
            inicio = inicio.Siguiente;

            if (inicio == null)
                fin = null;
            else
                inicio.Anterior = null;

            return vehiculo;
        }

        public string DeleteRear()
        {
            if (fin == null)
                return "No hay vehículos.";

            string vehiculo = fin.Dato;
            fin = fin.Anterior;

            if (fin == null)
                inicio = null;
            else
                fin.Siguiente = null;

            return vehiculo;
        }

        public void MostrarDeque()
        {
            Console.WriteLine("\nEstado del carril reversible:");

            NodoDeque? temp = inicio;
            while (temp != null)
            {
                Console.WriteLine("- " + temp.Dato);
                temp = temp.Siguiente;
            }
        }
    }
}
