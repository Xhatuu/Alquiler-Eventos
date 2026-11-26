using System.Data;
using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PEquipamiento
    {
        private Conexion Conexion = new Conexion();

        public List<Equipamiento> ListaEquipamientos()
        {
            string sql = "SELECT * FROM Equipamiento";
            DataSet datos = Conexion.Consultar(sql);
            List<Equipamiento> lista = new List<Equipamiento>();
            Controladora unaControladora = new Controladora();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Equipamiento unEquipamiento = new Equipamiento(
                    int.Parse(fila[0].ToString()),
                    fila[1].ToString(),
                    fila[2].ToString(),
                    unaControladora.BuscarDeposito(int.Parse(fila[3].ToString())),
                    unaControladora.BuscarTipoEquipamiento(int.Parse(fila[4].ToString())),
                    fila[5].ToString()
                    );
                lista.Add(unEquipamiento);
            }
            return lista;
        }

        public bool Alta(Equipamiento unEquipamiento)
        {
            string sql = "INSERT INTO Equipamiento (Id, Codigo, Estado, DepositoId, TipoEquipamientoId, Observaciones) "
                + "VALUES (" + unEquipamiento.Id + ", '" + Conexion.TextoSQL(unEquipamiento.Codigo) + "', '" + Conexion.TextoSQL(unEquipamiento.Estado) + "', " + unEquipamiento.Deposito.Id + ", " + unEquipamiento.TipoEquipamiento.Id + ", '" + Conexion.TextoSQL(unEquipamiento.Observaciones) + "')";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Equipamiento WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pCodigo, string pEstado, Deposito pDeposito, TipoEquipamiento pTipoEquipamiento, string pObservaciones)
        {
            string sql = "UPDATE Equipamiento SET Codigo = '" + Conexion.TextoSQL(pCodigo) + "', Estado = '" + Conexion.TextoSQL(pEstado) + "', DepositoId = " + pDeposito.Id + ", TipoEquipamientoId = " + pTipoEquipamiento.Id + ", Observaciones = '" + Conexion.TextoSQL(pObservaciones) + "' "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
