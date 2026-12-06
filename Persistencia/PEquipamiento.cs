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
            List<Deposito> depositos = new PDeposito().ListaDepositos();
            List<TipoEquipamiento> tipos = new PTipoEquipamiento().ListaTiposEquipamiento();

            foreach (DataRow fila in datos.Tables[0].Rows)
            {
                Deposito unDeposito = null;
                TipoEquipamiento unTipo = null;
                foreach (Deposito deposito in depositos)
                {
                    if (deposito.Id == int.Parse(fila[3].ToString()))
                    {
                        unDeposito = deposito;
                    }
                }
                foreach (TipoEquipamiento tipo in tipos)
                {
                    if (tipo.Id == int.Parse(fila[4].ToString()))
                    {
                        unTipo = tipo;
                    }
                }
                if (unDeposito == null)
                {
                    throw new Exception("Un equipamiento tiene un depósito o tipo que no existe.");
                }
                if (unTipo == null)
                {
                    throw new Exception("Un equipamiento tiene un depósito o tipo que no existe.");
                }
                int Cantidad = 0;
                if (unTipo.Individualizado)
                {
                    Cantidad = 1;
                }
                if (fila["Cantidad"].ToString() != "")
                {
                    Cantidad = int.Parse(fila["Cantidad"].ToString());
                }
                Equipamiento unEquipamiento = new Equipamiento(
                    int.Parse(fila[0].ToString()),
                    fila[1].ToString(),
                    fila[2].ToString(),
                    unDeposito,
                    unTipo,
                    fila[5].ToString(),
                    Cantidad
                    );
                lista.Add(unEquipamiento);
            }
            return lista;
        }

        public int ProximoId()
        {
            string sql = "SELECT (ISNULL(MAX(id),0)+1) FROM Equipamiento";
            DataSet datos = Conexion.Consultar(sql);
            DataRowCollection filas = datos.Tables[0].Rows;
            var campo = filas[0];
            int Id = int.Parse(campo[0].ToString());
            return Id;
        }

        public bool Alta(Equipamiento unEquipamiento)
        {
            string sql = "INSERT INTO Equipamiento (Id, Codigo, Estado, DepositoId, TipoEquipamientoId, Observaciones, Cantidad) "
                + "VALUES (" + unEquipamiento.Id + ", '" + unEquipamiento.Codigo + "', '" + unEquipamiento.Estado + "', " + unEquipamiento.Deposito.Id + ", " + unEquipamiento.TipoEquipamiento.Id + ", '" + unEquipamiento.Observaciones + "', " + unEquipamiento.Cantidad + ")";
            return Conexion.Ejecutar(sql);
        }

        public bool Baja(int pId)
        {
            string sql = "DELETE FROM Equipamiento WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }

        public bool Modificar(int pId, string pCodigo, string pEstado, Deposito pDeposito, TipoEquipamiento pTipoEquipamiento, string pObservaciones, int pCantidad)
        {
            string sql = "UPDATE Equipamiento SET Codigo = '" + pCodigo + "', Estado = '" + pEstado + "', DepositoId = " + pDeposito.Id + ", TipoEquipamientoId = " + pTipoEquipamiento.Id + ", Observaciones = '" + pObservaciones + "', Cantidad = " + pCantidad + " "
                + "WHERE Id = " + pId.ToString();
            return Conexion.Ejecutar(sql);
        }
    }
}
