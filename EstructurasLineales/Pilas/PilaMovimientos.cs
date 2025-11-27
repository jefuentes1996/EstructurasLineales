using System;

namespace EstructurasLineales.Pilas
{
    public class PilaMovimientos
    {
        private NodoPila? cima;

        public PilaMovimientos()
        {
            cima = null;
        }

        public void Push(string movimiento)
        {
            NodoPila nuevo = new NodoPila(movimiento);
            nuevo.Siguiente = cima;
            cima = nuevo;
        }

        public string Pop()
        {
            if (IsEmpty())
                return "No hay movimientos para deshacer.";

            string mov = cima!.Dato;
            cima = cima.Siguiente;
            return mov;
        }

        public bool IsEmpty()
        {
            return cima == null;
        }

        public void MostrarPila()
        {
            Console.WriteLine("\nMovimientos realizados:");

            NodoPila? temp = cima;
            while (temp != null)
            {
                Console.WriteLine("- " + temp.Dato);
                temp = temp.Siguiente;
            }
        }
    }
}
