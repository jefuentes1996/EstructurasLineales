namespace EstructurasLineales.ColasDobles
{
    public class NodoDeque
    {
        public string Dato { get; set; }
        public NodoDeque? Siguiente { get; set; }
        public NodoDeque? Anterior { get; set; }

        public NodoDeque(string dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
        }
    }
}
