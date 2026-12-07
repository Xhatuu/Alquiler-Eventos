using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PContratacion
    {
        private Conexion Conexion = new Conexion();

        public List<Contratacion> ListaContrataciones()
        {
            string sql = "SELECT * FROM Contratacion";
            DataSet datos = Conexion.Consultar(sql);
            List<Contratacion> lista = new List<Contratacion>();
            List<Cliente> clientes = new PCliente().ListaClientes();
            List<Evento> eventos = new PEvento().ListaEventos();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Cliente unCliente = null;
                Evento unEvento = null;
                foreach (Cliente cliente in clientes)
                {
                    if (cliente.Id == int.Parse(fila[2].ToString()))
                    {
                        unCliente = cliente;
                    }
                }
                foreach (Evento evento in eventos)
                {
                    if (evento.Id == int.Parse(fila[3].ToString()))
                    {
                        unEvento = evento;
                    }
                }
                Contratacion unaContratacion = new Contratacion(
                    int.Parse(fila[0].ToString()),
                    DateTime.Parse(fila[1].ToString()),
                    unCliente,
                    unEvento,
                    DateTime.Parse(fila[4].ToString()),
                    DateTime.Parse(fila[5].ToString()),
                    fila[6].ToString(),
                    ListaLineasContratacion(int.Parse(fila[0].ToString())),
                    double.Parse(fila[7].ToString()),
                    fila[8].ToString()
                    );
                if (unaContratacion.Cliente == null)
                {
                    throw new Exception("Una contratación tiene un cliente o evento que no existe.");
                }
                if (unaContratacion.Evento == null)
                {
                    throw new Exception("Una contratación tiene un cliente o evento que no existe.");
                }
                lista.Add(unaContratacion);
            }
            return lista;
        }

        public List<LineaContratacion> ListaLineasContratacion(int pIdContratacion)
        {
            string sql = "SELECT * FROM LineaContratacion WHERE ContratacionId = " + pIdContratacion.ToString() + " ORDER BY Id";
            DataSet datos = Conexion.Consultar(sql);
            List<LineaContratacion> lista = new List<LineaContratacion>();
            List<Equipamiento> equipamientos = new PEquipamiento().ListaEquipamientos();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Equipamiento unEquipamiento = null;
                foreach (Equipamiento equipo in equipamientos)
                {
                    if (equipo.Id == int.Parse(fila[1].ToString()))
                    {
                        unEquipamiento = equipo;
                    }
                }
                LineaContratacion unaLinea = new LineaContratacion(
                    int.Parse(fila[0].ToString()),
                    unEquipamiento,
                    int.Parse(fila[2].ToString()),
                    double.Parse(fila[3].ToString()),
                    double.Parse(fila[4].ToString())
                    );
                if (unaLinea.Equipamiento == null)
                {
                    throw new Exception("Una contratación tiene un equipamiento que no existe.");
                }
                lista.Add(unaLinea);
            }
            return lista;
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM Contratacion";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }

        public bool Alta(Contratacion unaContratacion)
        {
            string sql = "INSERT INTO Contratacion (Id, Fecha, ClienteId, EventoId, FechaInicio, FechaFin, EstadoSolicitud, Total, Observaciones) "
                + "VALUES (" + unaContratacion.Id + ", '" + unaContratacion.Fecha.ToShortDateString() + "', "
                + unaContratacion.Cliente.Id + ", " + unaContratacion.Evento.Id + ", '"
                + unaContratacion.FechaInicio.ToShortDateString() + "', '" + unaContratacion.FechaFin.ToShortDateString() + "', '"
                + unaContratacion.EstadoSolicitud + "', " + unaContratacion.Total + ", '"
                + unaContratacion.Observaciones + "')";

            if (Conexion.Ejecutar(sql))
            {
                return AltaLineasContratacion(unaContratacion.LineasContratacion, unaContratacion.Id);
            }
            return false;
        }
        public bool AltaLineasContratacion(List<LineaContratacion> lineasContratacion, int pIdContratacion)
        {
            string sql = "";
            foreach (LineaContratacion unaLinea in lineasContratacion)
            {
                sql += "INSERT INTO LineaContratacion (Id, ContratacionId, EquipamientoId, Cantidad, Precio, SubTotal) "
                    + "VALUES (" + unaLinea.Id + ", " + pIdContratacion + ", " + unaLinea.Equipamiento.Id + ", "
                    + unaLinea.Cantidad + ", " + unaLinea.Precio + ", "
                    + unaLinea.SubTotal + "); ";
            }
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Contratacion WHERE Id = " + pId.ToString();
            string sqlLineas = "DELETE FROM LineaContratacion WHERE ContratacionId = " + pId.ToString();
            Conexion.Ejecutar(sqlLineas);
            return Conexion.Ejecutar(sql);
        }

        public bool ModificarEstadoSolicitud(int pId, string pEstadoSolicitud)
        {
            string sql = "UPDATE Contratacion SET EstadoSolicitud = '" + pEstadoSolicitud + "' WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public int ProximoIdLinea()
        {
            string sql = "SELECT (ISNULL(MAX(Id),0)+1) FROM LineaContratacion";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }
    }
}
