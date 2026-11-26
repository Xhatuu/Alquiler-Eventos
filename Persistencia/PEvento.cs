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
                    int.Parse(fila[6].ToString())
                    );
                lista.Add(unEvento);
            }
            return lista;
        }

        public bool Alta(Evento unEvento)
        {
            string sql = "INSERT INTO Evento (Id, Nombre, Fecha, Ubicacion, HoraInicio, HoraFin, CantAsistentes) "
                + "VALUES (" + unEvento.Id + ", '" + Conexion.TextoSQL(unEvento.Nombre) + "', '" + unEvento.Fecha.ToShortDateString() + "', '" + Conexion.TextoSQL(unEvento.Ubicacion) + "', '" + unEvento.HoraInicio.ToString() + "', '" + unEvento.HoraFin.ToString() + "', " + unEvento.CantAsistentes + ")";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Evento WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pNombre, DateTime pFecha, string pUbicacion, string pHoraInicio, string pHoraFin, int pCantAsistentes)
        {
            string sql = "UPDATE Evento SET Nombre = '" + Conexion.TextoSQL(pNombre) + "', Fecha = '" + pFecha.ToShortDateString() + "', Ubicacion = '" + Conexion.TextoSQL(pUbicacion) + "', HoraInicio = '" + pHoraInicio.ToString() + "', HoraFin = '" + pHoraFin.ToString() + "', CantAsistentes = " + pCantAsistentes + " "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
