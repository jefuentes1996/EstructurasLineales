namespace EstructurasLineales.Pilas
{
    public class NodoPila
    {
        public string Dato { get; set; }
        public NodoPila? Siguiente { get; set; }  

        public NodoPila(string dato)
        {
            Dato = dato;
            Siguiente = null;                     
        }
    }
}
