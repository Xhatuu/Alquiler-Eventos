using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PTipoEquipamiento
    {
        private Conexion Conexion = new Conexion();

        public List<TipoEquipamiento> ListaTiposEquipamiento()
        {
            string sql = "SELECT * FROM TipoEquipamiento";
            DataSet datos = Conexion.Consultar(sql);
            List<TipoEquipamiento> lista = new List<TipoEquipamiento>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                TipoEquipamiento unTipoEquipamiento = new TipoEquipamiento(
                    int.Parse(fila[0].ToString()),
                    fila[1].ToString(),
                    fila[2].ToString(),
                    fila[3].ToString(),
                    bool.Parse(fila[4].ToString()),
                    int.Parse(fila[5].ToString()),
                    double.Parse(fila[6].ToString())
                    );
                lista.Add(unTipoEquipamiento);
            }
            return lista;
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM TipoEquipamiento";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }

        public bool Alta(TipoEquipamiento unTipoEquipamiento)
        {
            int Individualizado = 0;
            if (unTipoEquipamiento.Individualizado)
            {
                Individualizado = 1;
            }
            string sql = "INSERT INTO TipoEquipamiento (Id, Nombre, Descripcion, Caracteristicas, Individualizado, CantidadDisponible, PrecioAlquiler) "
                + "VALUES (" + unTipoEquipamiento.Id + ", '" + unTipoEquipamiento.Nombre + "', '" + unTipoEquipamiento.Descripcion + "', '" + unTipoEquipamiento.Caracteristicas + "', " + Individualizado + ", " + unTipoEquipamiento.CantidadDisponible + ", " + unTipoEquipamiento.PrecioAlquiler + ")";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM TipoEquipamiento WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pNombre, string pDescripcion, string pCaracteristicas, bool pIndividualizado, int pCantidadDisponible, double pPrecioAlquiler)
        {
            int Individualizado = 0;
            if (pIndividualizado)
            {
                Individualizado = 1;
            }
            string sql = "UPDATE TipoEquipamiento SET Nombre = '" + pNombre + "', Descripcion = '" + pDescripcion + "', Caracteristicas = '" + pCaracteristicas + "', Individualizado = " + Individualizado + ", CantidadDisponible = " + pCantidadDisponible + ", PrecioAlquiler = " + pPrecioAlquiler + " "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
