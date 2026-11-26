using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PCliente
    {
        private Conexion Conexion = new Conexion();

        public List<Cliente> ListaClientes()
        {
            string sql = "SELECT * FROM Cliente";
            DataSet datos = Conexion.Consultar(sql);
            List<Cliente> lista = new List<Cliente>();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Cliente unCliente = new Cliente(
                    int.Parse(fila[0].ToString()),
                    fila[1].ToString(),
                    fila[2].ToString(),
                    fila[3].ToString(),
                    fila[4].ToString(),
                    fila[5].ToString(),
                    fila[6].ToString(),
                    bool.Parse(fila[7].ToString())
                    );
                lista.Add(unCliente);
            }
            return lista;
        }

        public bool Alta(Cliente unCliente)
        {
            int Activo = 0;
            if (unCliente.Activo)
            {
                Activo = 1;
            }
            string sql = "INSERT INTO Cliente (Id, Nombre, Tipo, Documento, Direccion, Telefono, Email, Activo) "
                + "VALUES (" + unCliente.Id + ", '" + Conexion.TextoSQL(unCliente.Nombre) + "', '" + Conexion.TextoSQL(unCliente.Tipo) + "', '" + Conexion.TextoSQL(unCliente.Documento) + "', '" + Conexion.TextoSQL(unCliente.Direccion) + "', '" + Conexion.TextoSQL(unCliente.Telefono) + "', '" + Conexion.TextoSQL(unCliente.Email) + "', " + Activo + ")";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Cliente WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pNombre, string pTipo, string pDocumento, string pDireccion, string pTelefono, string pEmail, bool pActivo)
        {
            int Activo = 0;
            if (pActivo)
            {
                Activo = 1;
            }
            string sql = "UPDATE Cliente SET Nombre = '" + Conexion.TextoSQL(pNombre) + "', Tipo = '" + Conexion.TextoSQL(pTipo) + "', Documento = '" + Conexion.TextoSQL(pDocumento) + "', Direccion = '" + Conexion.TextoSQL(pDireccion) + "', Telefono = '" + Conexion.TextoSQL(pTelefono) + "', Email = '" + Conexion.TextoSQL(pEmail) + "', Activo = " + Activo + " "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
