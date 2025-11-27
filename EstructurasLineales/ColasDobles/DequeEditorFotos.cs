using System;

namespace EstructurasLineales.ColasDobles
{
    public class DequeEditorFotos
    {
        private NodoDeque? inicio;
        private NodoDeque? fin;

        public DequeEditorFotos()
        {
            inicio = null;
            fin = null;
        }

        // Insertar al frente
        public void InsertFront(string accion)
        {
            NodoDeque nuevo = new NodoDeque(accion);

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

        // Insertar atrás
        public void InsertRear(string accion)
        {
            NodoDeque nuevo = new NodoDeque(accion);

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

        // Eliminar desde el frente
        public string DeleteFront()
        {
            if (inicio == null)
                return "No hay acciones.";

            string accion = inicio.Dato;
            inicio = inicio.Siguiente;

            if (inicio == null)
                fin = null;
            else
                inicio.Anterior = null;

            return accion;
        }

        // Eliminar desde atrás
        public string DeleteRear()
        {
            if (fin == null)
                return "No hay acciones.";

            string accion = fin.Dato;
            fin = fin.Anterior;

            if (fin == null)
                inicio = null;
            else
                fin.Siguiente = null;

            return accion;
        }

        public void MostrarDeque()
        {
            Console.WriteLine("\nHistorial de acciones:");

            NodoDeque? temp = inicio;

            while (temp != null)
            {
                Console.WriteLine("- " + temp.Dato);
                temp = temp.Siguiente;
            }
        }
    }
}
