using System;

namespace EstructurasLineales.Colas
{
    public class ColaRestaurante
    {
        private NodoCola? inicio;
        private NodoCola? fin;

        public ColaRestaurante()
        {
            inicio = null;
            fin = null;
        }

        public void Enqueue(string cliente)
        {
            NodoCola nuevo = new NodoCola(cliente);

            if (fin != null)
            {
                fin.Siguiente = nuevo;
            }

            fin = nuevo;

            if (inicio == null)
                inicio = nuevo;
        }

        public string Dequeue()
        {
            if (IsEmpty())
                return "No hay clientes en la cola.";

            string cliente = inicio!.Dato;
            inicio = inicio.Siguiente;

            if (inicio == null)
                fin = null; 

            return cliente;
        }

        public bool IsEmpty()
        {
            return inicio == null;
        }

        public void MostrarCola()
        {
            Console.WriteLine("\nClientes en espera:");

            NodoCola? temp = inicio;
            while (temp != null)
            {
                Console.WriteLine("- " + temp.Dato);
                temp = temp.Siguiente;
            }
        }
    }
}
