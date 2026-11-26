namespace Alquiler_Eventos.Dominio
{
    public class LineaContratacion
    {
        private int aId;
        private Equipamiento aEquipamiento;
        private int aCantidad;
        private double aPrecio;
        private double aSubTotal;

        public int Id { get { return aId; } set { aId = value; } }
        public Equipamiento Equipamiento { get { return aEquipamiento; } set { aEquipamiento = value; } }
        public int Cantidad { get { return aCantidad; } set { aCantidad = value; } }
        public double Precio { get { return aPrecio; } set { aPrecio = value; } }
        public double SubTotal { get { return aSubTotal; } set { aSubTotal = value; } }

        public LineaContratacion(int pId, Equipamiento pEquipamiento, int pCantidad, double pPrecio, double pSubTotal)
        {
            aId = pId;
            aEquipamiento = pEquipamiento;
            aCantidad = pCantidad;
            aPrecio = pPrecio;
            aSubTotal = pSubTotal;
        }

        public LineaContratacion()
        {
            aId = 0;
            aEquipamiento = new Equipamiento();
            aCantidad = 0;
            aPrecio = 0;
            aSubTotal = 0;
        }
    }
}
