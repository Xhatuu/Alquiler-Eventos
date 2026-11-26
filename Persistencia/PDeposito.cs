using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PDeposito
    {
        private Conexion Conexion = new Conexion();

        public List<Deposito> ListaDepositos()
        {
            string sql = "SELECT * FROM Deposito";
            DataSet datos = Conexion.Consultar(sql);
            List<Deposito> lista = new List<Deposito>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Deposito unDeposito = new Deposito(
                    int.Parse(fila[0].ToString()),
                    fila[1].ToString(),
                    fila[2].ToString(),
                    fila[3].ToString()
                    );
                lista.Add(unDeposito);
            }
            return lista;
        }

        public bool Alta(Deposito unDeposito)
        {
            string sql = "INSERT INTO Deposito (Id, Nombre, Direccion, Descripcion) "
                + "VALUES (" + unDeposito.Id + ", '" + Conexion.TextoSQL(unDeposito.Nombre) + "', '" + Conexion.TextoSQL(unDeposito.Direccion) + "', '" + Conexion.TextoSQL(unDeposito.Descripcion) + "')";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Deposito WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pNombre, string pDireccion, string pDescripcion)
        {
            string sql = "UPDATE Deposito SET Nombre = '" + Conexion.TextoSQL(pNombre) + "', Direccion = '" + Conexion.TextoSQL(pDireccion) + "', Descripcion = '" + Conexion.TextoSQL(pDescripcion) + "' "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
