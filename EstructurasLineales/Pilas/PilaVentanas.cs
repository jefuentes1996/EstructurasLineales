using System;

namespace EstructurasLineales.Pilas
{
    public class PilaVentanas
    {
        private NodoPila? cima;  

        public PilaVentanas()
        {
            cima = null;        
        }

        public void Push(string ventana)
        {
            NodoPila nuevo = new NodoPila(ventana);
            nuevo.Siguiente = cima;   
            cima = nuevo;
        }

        public string Pop()
        {
            if (IsEmpty())
            {
                return "La pila está vacía.";
            }

            
            string ventana = cima!.Dato;
            cima = cima!.Siguiente;
            return ventana;
        }

        public string Peek()
        {
            return IsEmpty() ? "La pila está vacía." : cima!.Dato;
        }

        public bool IsEmpty()
        {
            return cima == null;
        }

        public void MostrarPila()
        {
            Console.WriteLine("\nContenido del historial:");

            NodoPila? temp = cima;
            while (temp != null)
            {
                Console.WriteLine($"- {temp.Dato}");
                temp = temp.Siguiente;
            }
        }
    }
}
