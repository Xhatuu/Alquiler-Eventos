using Alquiler_Eventos.Dominio;

namespace Alquiler_Eventos.Persistencia
{
    public class PControladora
    {
        #region Clientes

        public List<Cliente> ListaClientes()
        {
            return new PCliente().ListaClientes();
        }
        public int ProximoClienteId()
        {
            return new PCliente().ProximoId();
        }
        public bool AltaCliente(Cliente pCliente)
        {
            return new PCliente().Alta(pCliente);
        }
        public bool BajaCliente(int pId)
        {
            return new PCliente().Baja(pId);
        }
        public bool ModificarCliente(int pId, string pNombre, string pTipo, string pDocumento, string pDireccion, string pTelefono, string pEmail, bool pActivo)
        {
            return new PCliente().Modificar(pId, pNombre, pTipo, pDocumento, pDireccion, pTelefono, pEmail, pActivo);
        }
        #endregion

        #region Depositos

        public List<Deposito> ListaDepositos()
        {
            return new PDeposito().ListaDepositos();
        }
        public int ProximoDepositoId()
        {
            return new PDeposito().ProximoId();
        }
        public bool AltaDeposito(Deposito pDeposito)
        {
            return new PDeposito().Alta(pDeposito);
        }
        public bool BajaDeposito(int pId)
        {
            return new PDeposito().Baja(pId);
        }
        public bool ModificarDeposito(int pId, string pNombre, string pDireccion, string pDescripcion)
        {
            return new PDeposito().Modificar(pId, pNombre, pDireccion, pDescripcion);
        }
        #endregion

        #region TiposEquipamiento

        public List<TipoEquipamiento> ListaTiposEquipamiento()
        {
            return new PTipoEquipamiento().ListaTiposEquipamiento();
        }
        public int ProximoTipoEquipamientoId()
        {
            return new PTipoEquipamiento().ProximoId();
        }
        public bool AltaTipoEquipamiento(TipoEquipamiento pTipoEquipamiento)
        {
            return new PTipoEquipamiento().Alta(pTipoEquipamiento);
        }
        public bool BajaTipoEquipamiento(int pId)
        {
            return new PTipoEquipamiento().Baja(pId);
        }
        public bool ModificarTipoEquipamiento(int pId, string pNombre, string pDescripcion, string pCaracteristicas, bool pIndividualizado, int pCantidadDisponible, double pPrecioAlquiler)
        {
            return new PTipoEquipamiento().Modificar(pId, pNombre, pDescripcion, pCaracteristicas, pIndividualizado, pCantidadDisponible, pPrecioAlquiler);
        }
        #endregion

        #region Equipamientos

        public List<Equipamiento> ListaEquipamientos()
        {
            return new PEquipamiento().ListaEquipamientos();
        }
        public int ProximoEquipamientoId()
        {
            return new PEquipamiento().ProximoId();
        }
        public bool AltaEquipamiento(Equipamiento pEquipamiento)
        {
            return new PEquipamiento().Alta(pEquipamiento);
        }
        public bool BajaEquipamiento(int pId)
        {
            return new PEquipamiento().Baja(pId);
        }
        public bool ModificarEquipamiento(int pId, string pCodigo, string pEstado, Deposito pDeposito, TipoEquipamiento pTipoEquipamiento, string pObservaciones, int pCantidad)
        {
            return new PEquipamiento().Modificar(pId, pCodigo, pEstado, pDeposito, pTipoEquipamiento, pObservaciones, pCantidad);
        }
        #endregion


        #region Eventos

        public List<Evento> ListaEventos()
        {
            return new PEvento().ListaEventos();
        }
        public int ProximoEventoId()
        {
            return new PEvento().ProximoId();
        }
        public bool AltaEvento(Evento pEvento)
        {
            return new PEvento().Alta(pEvento);
        }
        public bool BajaEvento(int pId)
        {
            return new PEvento().Baja(pId);
        }
        public bool ModificarEvento(int pId, string pNombre, DateTime pFecha, string pUbicacion, string pHoraInicio, string pHoraFin, int pCantAsistentes, string pTipo)
        {
            return new PEvento().Modificar(pId, pNombre, pFecha, pUbicacion, pHoraInicio, pHoraFin, pCantAsistentes, pTipo);
        }
        #endregion

        #region Contrataciones

        public List<Contratacion> ListaContrataciones()
        {
            return new PContratacion().ListaContrataciones();
        }
        public int ProximoContratacionId()
        {
            return new PContratacion().ProximoId();
        }
        public bool AltaContratacion(Contratacion pContratacion)
        {
            return new PContratacion().Alta(pContratacion);
        }
        public bool BajaContratacion(int pId)
        {
            return new PContratacion().Baja(pId);
        }
        public bool ModificarEstadoSolicitud(int pId, string pEstadoSolicitud)
        {
            return new PContratacion().ModificarEstadoSolicitud(pId, pEstadoSolicitud);
        }
        public int ProximoLineaContratacionId()
        {
            return new PContratacion().ProximoIdLinea();
        }
        #endregion

    }
}
