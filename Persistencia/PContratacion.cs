using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PContratacion
    {
        private Conexion Conexion = new Conexion();

        public List<Contratacion> ListaContrataciones()
        {
            string sql = "SELECT Id, Fecha, ClienteId, EventoId, FechaInicio, FechaFin, EstadoSolicitud, Total, Observaciones FROM Contratacion";
            DataSet datos = Conexion.Consultar(sql);
            List<Contratacion> lista = new List<Contratacion>();
            Controladora unaControladora = new Controladora();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Contratacion unaContratacion = new Contratacion(
                    int.Parse(fila[0].ToString()),
                    DateTime.Parse(fila[1].ToString()),
                    unaControladora.BuscarCliente(int.Parse(fila[2].ToString())),
                    unaControladora.BuscarEvento(int.Parse(fila[3].ToString())),
                    DateTime.Parse(fila[4].ToString()),
                    DateTime.Parse(fila[5].ToString()),
                    fila[6].ToString(),
                    ListaLineasContratacion(int.Parse(fila[0].ToString())),
                    double.Parse(fila[7].ToString()),
                    fila[8].ToString()
                    );
                if (unaContratacion.Cliente == null || unaContratacion.Evento == null)
                {
                    throw new Exception("Una contratación tiene un cliente o evento que no existe.");
                }
                lista.Add(unaContratacion);
            }
            return lista;
        }

        public List<LineaContratacion> ListaLineasContratacion(int pIdContratacion)
        {
            string sql = "SELECT Id, EquipamientoId, Cantidad, Precio, SubTotal FROM LineaContratacion WHERE ContratacionId = " + pIdContratacion.ToString() + " ORDER BY Id";
            DataSet datos = Conexion.Consultar(sql);
            List<LineaContratacion> lista = new List<LineaContratacion>();
            Controladora unaControladora = new Controladora();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                LineaContratacion unaLinea = new LineaContratacion(
                    int.Parse(fila[0].ToString()),
                    unaControladora.BuscarEquipamiento(int.Parse(fila[1].ToString())),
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

        public bool Alta(Contratacion unaContratacion)
        {
            string sql = "INSERT INTO Contratacion (Id, Fecha, ClienteId, EventoId, FechaInicio, FechaFin, EstadoSolicitud, Total, Observaciones) "
                + "VALUES (" + unaContratacion.Id + ", '" + unaContratacion.Fecha.ToShortDateString() + "', "
                + unaContratacion.Cliente.Id + ", " + unaContratacion.Evento.Id + ", '"
                + unaContratacion.FechaInicio.ToShortDateString() + "', '" + unaContratacion.FechaFin.ToShortDateString() + "', '"
                + Conexion.TextoSQL(unaContratacion.EstadoSolicitud) + "', " + Conexion.NumeroSQL(unaContratacion.Total) + ", '"
                + Conexion.TextoSQL(unaContratacion.Observaciones) + "'); ";

            foreach (LineaContratacion unaLinea in unaContratacion.LineasContratacion)
            {
                sql += "INSERT INTO LineaContratacion (Id, ContratacionId, EquipamientoId, Cantidad, Precio, SubTotal) "
                    + "VALUES (" + unaLinea.Id + ", " + unaContratacion.Id + ", " + unaLinea.Equipamiento.Id + ", "
                    + unaLinea.Cantidad + ", " + Conexion.NumeroSQL(unaLinea.Precio) + ", "
                    + Conexion.NumeroSQL(unaLinea.SubTotal) + "); ";
            }
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM LineaContratacion WHERE ContratacionId = " + pId.ToString() + "; "
                + "DELETE FROM Contratacion WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool ModificarEstadoSolicitud(int pId, string pEstadoSolicitud)
        {
            string sql = "UPDATE Contratacion SET EstadoSolicitud = '" + Conexion.TextoSQL(pEstadoSolicitud) + "' WHERE Id = " + pId.ToString();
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
