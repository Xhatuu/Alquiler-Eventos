namespace Alquiler_Eventos.Dominio
{
    public class Evento
    {
        private int aId;
        private string aNombre;
        private string aTipo;
        private DateTime aFecha;
        private string aUbicacion;
        private string aHoraInicio;
        private string aHoraFin;
        private int aCantAsistentes;

        public int Id { get { return aId; } set { aId = value; } }
        public string Nombre { get { return aNombre; } set { aNombre = value; } }
        public string Tipo { get { return aTipo; } set { aTipo = value; } }
        public DateTime Fecha { get { return aFecha; } set { aFecha = value; } }
        public string Ubicacion { get { return aUbicacion; } set { aUbicacion = value; } }
        public string HoraInicio { get { return aHoraInicio; } set { aHoraInicio = value; } }
        public string HoraFin { get { return aHoraFin; } set { aHoraFin = value; } }
        public int CantAsistentes { get { return aCantAsistentes; } set { aCantAsistentes = value; } }

        public Evento(int pId, string pNombre, string pTipo, DateTime pFecha, string pUbicacion, string pHoraInicio,  string pHoraFin, int pCantAsistentes)
        {
            aId = pId;
            aNombre = pNombre;
            aTipo = pTipo;
            aFecha = pFecha;
            aUbicacion = pUbicacion;
            aHoraInicio = pHoraInicio;
            aHoraFin = pHoraFin;
            aCantAsistentes = pCantAsistentes;
        }

        public Evento()
        {
            aId = 0;
            aNombre = "";
            aTipo = "";
            aFecha = DateTime.Now;
            aUbicacion = "";
            aHoraInicio = "";
            aHoraFin = "";
            aCantAsistentes = 0;
        }

    }
}
