using Alquiler_Eventos.Persistencia;

namespace Alquiler_Eventos.Dominio
{
    public class Controladora
    {
        private PControladora Persistencia;
        private static List<LineaContratacion> aListaLineasContratacion = new List<LineaContratacion>();

        public Controladora()
        {
            Persistencia = new PControladora();
        }

        #region Clientes

        public List<Cliente> ListarClientes()
        {
            return Persistencia.ListaClientes();
        }
        public Cliente BuscarCliente(int pId)
        {
            foreach (Cliente unCliente in ListarClientes())
            {
                if (unCliente.Id == pId)
                {
                    return unCliente;
                }
            }
            return null;
        }
        public bool AltaCliente(Cliente pCliente)
        {
            ValidarTipoCliente(pCliente.Tipo);
            Cliente ComparoCliente = BuscarCliente(pCliente.Id);
            if (ComparoCliente == null)
            {
                return Persistencia.AltaCliente(pCliente);
            }
            return false;
        }
        public bool BajaCliente(int pId)
        {
            Cliente ClienteAEliminar = BuscarCliente(pId);
            if (ClienteAEliminar != null)
            {
                foreach (Contratacion unaContratacion in ListarContrataciones())
                {
                    if (unaContratacion.Cliente.Id == pId)
                    {
                        throw new Exception("No se puede eliminar el cliente porque tiene contrataciones registradas.");
                    }
                }
                return Persistencia.BajaCliente(pId);
            }
            return false;
        }
        public bool ModificarCliente(int pId, string pNombre, string pTipo, string pDocumento, string pDireccion, string pTelefono, string pEmail, bool pActivo)
        {
            ValidarTipoCliente(pTipo);
            Cliente ClienteAModificar = BuscarCliente(pId);
            if (ClienteAModificar != null)
            {
                if (Persistencia.ModificarCliente(pId, pNombre, pTipo, pDocumento, pDireccion, pTelefono, pEmail, pActivo))
                {
                    ClienteAModificar.Nombre = pNombre;
                    ClienteAModificar.Tipo = pTipo;
                    ClienteAModificar.Documento = pDocumento;
                    ClienteAModificar.Direccion = pDireccion;
                    ClienteAModificar.Telefono = pTelefono;
                    ClienteAModificar.Email = pEmail;
                    ClienteAModificar.Activo = pActivo;
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region Depositos

        public List<Deposito> ListarDepositos()
        {
            return Persistencia.ListaDepositos();
        }
        public Deposito BuscarDeposito(int pId)
        {
            foreach (Deposito unDeposito in ListarDepositos())
            {
                if (unDeposito.Id == pId)
                {
                    return unDeposito;
                }
            }
            return null;
        }
        public bool AltaDeposito(Deposito pDeposito)
        {
            Deposito ComparoDeposito = BuscarDeposito(pDeposito.Id);
            if (ComparoDeposito == null)
            {
                return Persistencia.AltaDeposito(pDeposito);
            }
            return false;
        }
        public bool BajaDeposito(int pId)
        {
            Deposito DepositoAEliminar = BuscarDeposito(pId);
            if (DepositoAEliminar != null)
            {
                foreach (Equipamiento unEquipamiento in ListarEquipamientos())
                {
                    if (unEquipamiento.Deposito.Id == pId)
                    {
                        throw new Exception("No se puede eliminar: hay equipamiento que utiliza este registro.");
                    }
                }
                return Persistencia.BajaDeposito(pId);
            }
            return false;
        }
        public bool ModificarDeposito(int pId, string pNombre, string pDireccion, string pDescripcion)
        {
            Deposito DepositoAModificar = BuscarDeposito(pId);
            if (DepositoAModificar != null)
            {
                if (Persistencia.ModificarDeposito(pId, pNombre, pDireccion, pDescripcion))
                {
                    DepositoAModificar.Nombre = pNombre;
                    DepositoAModificar.Direccion = pDireccion;
                    DepositoAModificar.Descripcion = pDescripcion;
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region TiposEquipamiento

        public List<TipoEquipamiento> ListarTiposEquipamiento()
        {
            return Persistencia.ListaTiposEquipamiento();
        }
        public TipoEquipamiento BuscarTipoEquipamiento(int pId)
        {
            foreach (TipoEquipamiento unTipoEquipamiento in ListarTiposEquipamiento())
            {
                if (unTipoEquipamiento.Id == pId)
                {
                    return unTipoEquipamiento;
                }
            }
            return null;
        }
        public bool AltaTipoEquipamiento(TipoEquipamiento pTipoEquipamiento)
        {
            TipoEquipamiento ComparoTipoEquipamiento = BuscarTipoEquipamiento(pTipoEquipamiento.Id);
            if (ComparoTipoEquipamiento == null)
            {
                return Persistencia.AltaTipoEquipamiento(pTipoEquipamiento);
            }
            return false;
        }
        public bool BajaTipoEquipamiento(int pId)
        {
            TipoEquipamiento TipoEquipamientoAEliminar = BuscarTipoEquipamiento(pId);
            if (TipoEquipamientoAEliminar != null)
            {
                foreach (Equipamiento unEquipamiento in ListarEquipamientos())
                {
                    if (unEquipamiento.TipoEquipamiento.Id == pId)
                    {
                        throw new Exception("No se puede eliminar: hay equipamiento que utiliza este registro.");
                    }
                }
                return Persistencia.BajaTipoEquipamiento(pId);
            }
            return false;
        }
        public bool ModificarTipoEquipamiento(int pId, string pNombre, string pDescripcion, string pCaracteristicas, bool pIndividualizado, int pCantidadDisponible, double pPrecioAlquiler)
        {
            TipoEquipamiento TipoEquipamientoAModificar = BuscarTipoEquipamiento(pId);
            if (TipoEquipamientoAModificar != null)
            {
                if (Persistencia.ModificarTipoEquipamiento(pId, pNombre, pDescripcion, pCaracteristicas, pIndividualizado, pCantidadDisponible, pPrecioAlquiler))
                {
                    TipoEquipamientoAModificar.Nombre = pNombre;
                    TipoEquipamientoAModificar.Descripcion = pDescripcion;
                    TipoEquipamientoAModificar.Caracteristicas = pCaracteristicas;
                    TipoEquipamientoAModificar.Individualizado = pIndividualizado;
                    TipoEquipamientoAModificar.CantidadDisponible = pCantidadDisponible;
                    TipoEquipamientoAModificar.PrecioAlquiler = pPrecioAlquiler;
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region Equipamientos

        public List<Equipamiento> ListarEquipamientos()
        {
            return Persistencia.ListaEquipamientos();
        }
        public Equipamiento BuscarEquipamiento(int pId)
        {
            foreach (Equipamiento unEquipamiento in ListarEquipamientos())
            {
                if (unEquipamiento.Id == pId)
                {
                    return unEquipamiento;
                }
            }
            return null;
        }
        public bool AltaEquipamiento(Equipamiento pEquipamiento)
        {
            Equipamiento ComparoEquipamiento = BuscarEquipamiento(pEquipamiento.Id);
            if (ComparoEquipamiento == null)
            {
                if (BuscarDeposito(pEquipamiento.Deposito.Id) == null || BuscarTipoEquipamiento(pEquipamiento.TipoEquipamiento.Id) == null)
                {
                    return false;
                }
                return Persistencia.AltaEquipamiento(pEquipamiento);
            }
            return false;
        }
        public bool BajaEquipamiento(int pId)
        {
            Equipamiento EquipamientoAEliminar = BuscarEquipamiento(pId);
            if (EquipamientoAEliminar != null)
            {
                foreach (Contratacion unaContratacion in ListarContrataciones())
                {
                    foreach (LineaContratacion unaLinea in unaContratacion.LineasContratacion)
                    {
                        if (unaLinea.Equipamiento.Id == pId)
                        {
                            throw new Exception("No se puede eliminar el equipamiento porque tiene contrataciones registradas.");
                        }
                    }
                }
                return Persistencia.BajaEquipamiento(pId);
            }
            return false;
        }
        public bool ModificarEquipamiento(int pId, string pCodigo, string pEstado, Deposito pDeposito, TipoEquipamiento pTipoEquipamiento, string pObservaciones)
        {
            Equipamiento EquipamientoAModificar = BuscarEquipamiento(pId);
            if (EquipamientoAModificar != null)
            {
                if (BuscarDeposito(pDeposito.Id) == null || BuscarTipoEquipamiento(pTipoEquipamiento.Id) == null)
                {
                    return false;
                }
                if (Persistencia.ModificarEquipamiento(pId, pCodigo, pEstado, pDeposito, pTipoEquipamiento, pObservaciones))
                {
                    EquipamientoAModificar.Codigo = pCodigo;
                    EquipamientoAModificar.Estado = pEstado;
                    EquipamientoAModificar.Deposito = pDeposito;
                    EquipamientoAModificar.TipoEquipamiento = pTipoEquipamiento;
                    EquipamientoAModificar.Observaciones = pObservaciones;
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region Eventos

        public List<Evento> ListarEventos()
        {
            return Persistencia.ListaEventos();
        }
        public Evento BuscarEvento(int pId)
        {
            foreach (Evento unEvento in ListarEventos())
            {
                if (unEvento.Id == pId)
                {
                    return unEvento;
                }
            }
            return null;
        }
        public bool AltaEvento(Evento pEvento)
        {
            ValidarEvento(pEvento.Nombre, pEvento.Ubicacion, pEvento.HoraInicio, pEvento.HoraFin, pEvento.CantAsistentes);
            Evento ComparoEvento = BuscarEvento(pEvento.Id);
            if (ComparoEvento == null)
            {
                return Persistencia.AltaEvento(pEvento);
            }
            return false;
        }
        public bool BajaEvento(int pId)
        {
            Evento EventoAEliminar = BuscarEvento(pId);
            if (EventoAEliminar != null)
            {
                foreach (Contratacion unaContratacion in ListarContrataciones())
                {
                    if (unaContratacion.Evento.Id == pId)
                    {
                        throw new Exception("No se puede eliminar el evento porque tiene contrataciones registradas.");
                    }
                }
                return Persistencia.BajaEvento(pId);
            }
            return false;
        }
        public bool ModificarEvento(int pId, string pNombre, DateTime pFecha, string pUbicacion, string pHoraInicio, string pHoraFin, int pCantAsistentes)
        {
            ValidarEvento(pNombre, pUbicacion, pHoraInicio, pHoraFin, pCantAsistentes);
            Evento EventoAModificar = BuscarEvento(pId);
            if (EventoAModificar != null)
            {
                foreach (Contratacion unaContratacion in ListarContrataciones())
                {
                    DateTime FechaEvento = DateTime.Parse(pFecha.ToShortDateString());
                    DateTime FechaInicio = DateTime.Parse(unaContratacion.FechaInicio.ToShortDateString());
                    DateTime FechaFin = DateTime.Parse(unaContratacion.FechaFin.ToShortDateString());
                    if (unaContratacion.Evento.Id == pId && (FechaEvento < FechaInicio || FechaEvento > FechaFin))
                    {
                        throw new Exception("La nueva fecha del evento queda fuera del período de una contratación registrada.");
                    }
                }
                if (Persistencia.ModificarEvento(pId, pNombre, pFecha, pUbicacion, pHoraInicio, pHoraFin, pCantAsistentes))
                {
                    EventoAModificar.Nombre = pNombre;
                    EventoAModificar.Fecha = pFecha;
                    EventoAModificar.Ubicacion = pUbicacion;
                    EventoAModificar.HoraInicio = pHoraInicio;
                    EventoAModificar.HoraFin = pHoraFin;
                    EventoAModificar.CantAsistentes = pCantAsistentes;
                    return true;
                }
            }
            return false;
        }
        #endregion

        #region Contrataciones

        public List<Contratacion> ListarContrataciones()
        {
            return Persistencia.ListaContrataciones();
        }
        public List<LineaContratacion> ListarLineasContratacion()
        {
            return aListaLineasContratacion;
        }
        public bool AltaLineaContratacion(LineaContratacion pLineaContratacion)
        {
            int IdLinea = 1;
            foreach (LineaContratacion unaLinea in aListaLineasContratacion)
            {
                if (unaLinea.Id >= IdLinea)
                {
                    IdLinea = unaLinea.Id + 1;
                }
            }
            pLineaContratacion.Id = IdLinea;
            aListaLineasContratacion.Add(pLineaContratacion);
            return true;
        }
        public bool BajaLineaContratacion(int pId)
        {
            LineaContratacion LineaAEliminar = null;
            foreach (LineaContratacion unaLinea in aListaLineasContratacion)
            {
                if (unaLinea.Id == pId)
                {
                    LineaAEliminar = unaLinea;
                }
            }
            if (LineaAEliminar != null)
            {
                aListaLineasContratacion.Remove(LineaAEliminar);
                return true;
            }
            return false;
        }
        public void LimpiarLineasContratacion()
        {
            aListaLineasContratacion.Clear();
        }

        public Contratacion BuscarContratacion(int pId)
        {
            foreach (Contratacion unaContratacion in ListarContrataciones())
            {
                if (unaContratacion.Id == pId)
                {
                    return unaContratacion;
                }
            }
            return null;
        }
        public bool AltaContratacion(Contratacion pContratacion)
        {
            ValidarContratacion(pContratacion);
            Contratacion ComparoContratacion = BuscarContratacion(pContratacion.Id);
            if (ComparoContratacion == null)
            {
                if (Persistencia.AltaContratacion(pContratacion))
                {
                    LimpiarLineasContratacion();
                    return true;
                }
            }
            return false;
        }
        public bool BajaContratacion(int pId)
        {
            Contratacion ContratacionAEliminar = BuscarContratacion(pId);
            if (ContratacionAEliminar != null)
            {
                return Persistencia.BajaContratacion(pId);
            }
            return false;
        }
        public bool ModificarEstadoSolicitud(int pId, string pEstadoSolicitud)
        {
            ValidarEstadoSolicitud(pEstadoSolicitud);
            Contratacion ContratacionAModificar = BuscarContratacion(pId);
            if (ContratacionAModificar != null)
            {
                return Persistencia.ModificarEstadoSolicitud(pId, pEstadoSolicitud);
            }
            return false;
        }

        private void ValidarEstadoSolicitud(string pEstadoSolicitud)
        {
            if (pEstadoSolicitud != "Aprobada" && pEstadoSolicitud != "Rechazada")
            {
                throw new Exception("Debe seleccionar Aprobada o Rechazada para el estado de la solicitud.");
            }
        }
        private void ValidarContratacion(Contratacion pContratacion)
        {
            if (pContratacion.Id <= 0)
            {
                throw new Exception("El ID de la contratación debe ser mayor que cero.");
            }
            ValidarEstadoSolicitud(pContratacion.EstadoSolicitud);
            DateTime FechaInicio = DateTime.Parse(pContratacion.FechaInicio.ToShortDateString());
            DateTime FechaFin = DateTime.Parse(pContratacion.FechaFin.ToShortDateString());
            if (FechaFin < FechaInicio)
            {
                throw new Exception("La fecha de fin del alquiler no puede ser anterior a la fecha de inicio.");
            }
            Cliente unCliente = BuscarCliente(pContratacion.Cliente.Id);
            if (unCliente == null || !unCliente.Activo)
            {
                throw new Exception("Debe seleccionar un cliente existente y activo.");
            }
            Evento unEvento = BuscarEvento(pContratacion.Evento.Id);
            if (unEvento == null)
            {
                throw new Exception("Debe seleccionar un evento existente.");
            }
            DateTime FechaEvento = DateTime.Parse(unEvento.Fecha.ToShortDateString());
            if (FechaEvento < FechaInicio || FechaEvento > FechaFin)
            {
                throw new Exception("La fecha del evento debe estar dentro del período de alquiler.");
            }
            if (pContratacion.LineasContratacion == null || pContratacion.LineasContratacion.Count == 0)
            {
                throw new Exception("Debe agregar al menos un equipamiento a la contratación.");
            }
            List<Equipamiento> equipamientos = ListarEquipamientos();
            List<int> equiposAgregados = new List<int>();
            double Total = 0;
            int IdLinea = Persistencia.ProximoLineaContratacionId();
            foreach (LineaContratacion unaLinea in pContratacion.LineasContratacion)
            {
                Equipamiento unEquipamiento = null;
                foreach (Equipamiento unEquipo in equipamientos)
                {
                    if (unEquipo.Id == unaLinea.Equipamiento.Id)
                    {
                        unEquipamiento = unEquipo;
                    }
                }
                if (unEquipamiento == null)
                {
                    throw new Exception("Uno de los equipamientos seleccionados no existe.");
                }
                foreach (int IdEquipamiento in equiposAgregados)
                {
                    if (IdEquipamiento == unEquipamiento.Id)
                    {
                        throw new Exception("No se puede agregar el mismo equipamiento dos veces.");
                    }
                }
                if (unaLinea.Cantidad <= 0)
                {
                    throw new Exception("La cantidad debe ser mayor que cero.");
                }
                if (unEquipamiento.TipoEquipamiento.Individualizado && unaLinea.Cantidad != 1)
                {
                    throw new Exception("La cantidad de un equipamiento individualizado debe ser uno.");
                }
                if (unEquipamiento.TipoEquipamiento.PrecioAlquiler < 0)
                {
                    throw new Exception("El precio de alquiler no puede ser negativo.");
                }
                unaLinea.Id = IdLinea;
                unaLinea.Equipamiento = unEquipamiento;
                unaLinea.Precio = unEquipamiento.TipoEquipamiento.PrecioAlquiler;
                unaLinea.SubTotal = unaLinea.Precio * unaLinea.Cantidad;
                Total += unaLinea.SubTotal;
                equiposAgregados.Add(unEquipamiento.Id);
                IdLinea += 1;
            }
            pContratacion.Cliente = unCliente;
            pContratacion.Evento = unEvento;
            pContratacion.Total = Total;
        }
        #endregion

        private void ValidarTipoCliente(string pTipo)
        {
            if (pTipo != "Particular" && pTipo != "Empresa" && pTipo != "Organizacion")
            {
                throw new Exception("Debe seleccionar Particular, Empresa u Organización.");
            }
        }
        private void ValidarEvento(string pNombre, string pUbicacion, string pHoraInicio, string pHoraFin, int pCantAsistentes)
        {
            if (string.IsNullOrEmpty(pNombre) || string.IsNullOrEmpty(pUbicacion))
            {
                throw new Exception("Debe ingresar el nombre y la ubicación del evento.");
            }
            DateTime HoraInicio;
            DateTime HoraFin;
            try
            {
                HoraInicio = DateTime.Parse(pHoraInicio);
                HoraFin = DateTime.Parse(pHoraFin);
            }
            catch (Exception)
            {
                throw new Exception("Debe ingresar horas válidas para el evento.");
            }
            if (HoraFin <= HoraInicio)
            {
                throw new Exception("La hora de fin debe ser posterior a la hora de inicio.");
            }
            if (pCantAsistentes <= 0)
            {
                throw new Exception("La cantidad de asistentes debe ser mayor que cero.");
            }
        }
    }
}
