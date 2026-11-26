namespace Alquiler_Eventos.Dominio
{
    public class Contratacion
    {
        private int aId;
        private DateTime aFecha;
        private Cliente aCliente;
        private Evento aEvento;
        private DateTime aFechaInicio;
        private DateTime aFechaFin;
        private string aEstadoSolicitud;
        private List<LineaContratacion> aLineasContratacion;
        private double aTotal;
        private string aObservaciones;

        public int Id { get { return aId; } set { aId = value; } }
        public DateTime Fecha { get { return aFecha; } set { aFecha = value; } }
        public Cliente Cliente { get { return aCliente; } set { aCliente = value; } }
        public Evento Evento { get { return aEvento; } set { aEvento = value; } }
        public DateTime FechaInicio { get { return aFechaInicio; } set { aFechaInicio = value; } }
        public DateTime FechaFin { get { return aFechaFin; } set { aFechaFin = value; } }
        public string EstadoSolicitud { get { return aEstadoSolicitud; } set { aEstadoSolicitud = value; } }
        public List<LineaContratacion> LineasContratacion { get { return aLineasContratacion; } set { aLineasContratacion = value; } }
        public double Total { get { return aTotal; } set { aTotal = value; } }
        public string Observaciones { get { return aObservaciones; } set { aObservaciones = value; } }

        public Contratacion(int pId, DateTime pFecha, Cliente pCliente, Evento pEvento, DateTime pFechaInicio, DateTime pFechaFin, string pEstadoSolicitud, List<LineaContratacion> pLineasContratacion, double pTotal, string pObservaciones)
        {
            aId = pId;
            aFecha = pFecha;
            aCliente = pCliente;
            aEvento = pEvento;
            aFechaInicio = pFechaInicio;
            aFechaFin = pFechaFin;
            aEstadoSolicitud = pEstadoSolicitud;
            aLineasContratacion = pLineasContratacion;
            aTotal = pTotal;
            aObservaciones = pObservaciones;
        }

        public Contratacion()
        {
            aId = 0;
            aFecha = DateTime.Now;
            aCliente = new Cliente();
            aEvento = new Evento();
            aFechaInicio = DateTime.Now;
            aFechaFin = DateTime.Now;
            aEstadoSolicitud = "Aprobada";
            aLineasContratacion = new List<LineaContratacion>();
            aTotal = 0;
            aObservaciones = "";
        }
    }
}
