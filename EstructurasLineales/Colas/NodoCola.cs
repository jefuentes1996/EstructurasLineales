namespace EstructurasLineales.Colas
{
    public class NodoCola
    {
        public string Dato { get; set; }
        public NodoCola? Siguiente { get; set; }

        public NodoCola(string dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
