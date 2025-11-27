using System;

namespace EstructurasLineales.Colas
{
    public class ColaPaquetesBodega
    {
        private NodoCola? inicio;
        private NodoCola? fin;

        public ColaPaquetesBodega()
        {
            inicio = null;
            fin = null;
        }

        public void Enqueue(string paquete)
        {
            NodoCola nuevo = new NodoCola(paquete);

            if (fin != null)
                fin.Siguiente = nuevo;

            fin = nuevo;

            if (inicio == null)
                inicio = nuevo;
        }

        public string Dequeue()
        {
            if (IsEmpty())
                return "No hay paquetes en la cola.";

            string paquete = inicio!.Dato;
            inicio = inicio.Siguiente;

            if (inicio == null)
                fin = null;

            return paquete;
        }

        public bool IsEmpty()
        {
            return inicio == null;
        }

        public void MostrarCola()
        {
            Console.WriteLine("\nContenido de la bodega:");

            NodoCola? temp = inicio;
            while (temp != null)
            {
                Console.WriteLine("- " + temp.Dato);
                temp = temp.Siguiente;
            }
        }
    }
}
