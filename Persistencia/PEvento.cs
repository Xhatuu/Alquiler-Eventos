using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PEvento
    {
        private Conexion Conexion = new Conexion();

        public List<Evento> ListaEventos()
        {
            string sql = "SELECT * FROM Evento";
            DataSet datos = Conexion.Consultar(sql);
            List<Evento> lista = new List<Evento>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Evento unEvento = new Evento(
                    int.Parse(fila[0].ToString()),
                    fila[1].ToString(),
                    DateTime.Parse(fila[2].ToString()),
                    fila[3].ToString(),
                    fila[4].ToString(),
                    fila[5].ToString(),
                    int.Parse(fila[6].ToString()),
                    fila["Tipo"].ToString()
                    );
                lista.Add(unEvento);
            }
            return lista;
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM Evento";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }

        public bool Alta(Evento unEvento)
        {
            string sql = "INSERT INTO Evento (Id, Nombre, Fecha, Ubicacion, HoraInicio, HoraFin, CantAsistentes, Tipo) "
                + "VALUES (" + unEvento.Id + ", '" + unEvento.Nombre + "', '" + unEvento.Fecha.ToShortDateString() + "', '" + unEvento.Ubicacion + "', '" + unEvento.HoraInicio.ToString() + "', '" + unEvento.HoraFin.ToString() + "', " + unEvento.CantAsistentes + ", '" + unEvento.Tipo + "')";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Evento WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pNombre, DateTime pFecha, string pUbicacion, string pHoraInicio, string pHoraFin, int pCantAsistentes, string pTipo)
        {
            string sql = "UPDATE Evento SET Nombre = '" + pNombre + "', Fecha = '" + pFecha.ToShortDateString() + "', Ubicacion = '" + pUbicacion + "', HoraInicio = '" + pHoraInicio.ToString() + "', HoraFin = '" + pHoraFin.ToString() + "', CantAsistentes = " + pCantAsistentes + ", Tipo = '" + pTipo + "' "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
