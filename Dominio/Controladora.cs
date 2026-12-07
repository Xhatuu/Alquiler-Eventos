using Alquiler_Eventos.Persistencia;

namespace Alquiler_Eventos.Dominio
{
    public class Controladora
    {
        private PControladora Persistencia;
        private static List<Cliente> aListaClientes = new List<Cliente>();
        private static List<Deposito> aListaDepositos = new List<Deposito>();
        private static List<TipoEquipamiento> aListaTiposEquipamiento = new List<TipoEquipamiento>();
        private static List<Equipamiento> aListaEquipamientos = new List<Equipamiento>();
        private static List<Evento> aListaEventos = new List<Evento>();
        private static List<Contratacion> aListaContrataciones = new List<Contratacion>();
        private static List<LineaContratacion> aListaLineasContratacion = new List<LineaContratacion>();

        public Controladora()
        {
            Persistencia = new PControladora();
        }

        #region Clientes

        public List<Cliente> ListarClientes()
        {
            aListaClientes = Persistencia.ListaClientes();
            return aListaClientes;
        }
        public int ProximoIdCliente()
        {
            return Persistencia.ProximoClienteId();
        }
        public Cliente BuscarCliente(int pId)
        {
            ListarClientes();
            foreach (Cliente unCliente in aListaClientes)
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
            Cliente ComparoCliente = BuscarCliente(pCliente.Id);
            if (ComparoCliente == null)
            {
                if (Persistencia.AltaCliente(pCliente))
                {
                    aListaClientes.Add(pCliente);
                    return true;
                }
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
                if (Persistencia.BajaCliente(pId))
                {
                    aListaClientes.Remove(ClienteAEliminar);
                    return true;
                }
            }
            return false;
        }
        public bool ModificarCliente(int pId, string pNombre, string pTipo, string pDocumento, string pDireccion, string pTelefono, string pEmail, bool pActivo)
        {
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
            aListaDepositos = Persistencia.ListaDepositos();
            return aListaDepositos;
        }
        public Deposito BuscarDeposito(int pId)
        {
            ListarDepositos();
            foreach (Deposito unDeposito in aListaDepositos)
            {
                if (unDeposito.Id == pId)
                {
                    return unDeposito;
                }
            }
            return null;
        }
        public int ProximoIdDeposito()
        {
            return Persistencia.ProximoDepositoId();
        }
        public bool AltaDeposito(Deposito pDeposito)
        {
            Deposito ComparoDeposito = BuscarDeposito(pDeposito.Id);
            if (ComparoDeposito == null)
            {
                if (Persistencia.AltaDeposito(pDeposito))
                {
                    aListaDepositos.Add(pDeposito);
                    return true;
                }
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
                if (Persistencia.BajaDeposito(pId))
                {
                    aListaDepositos.Remove(DepositoAEliminar);
                    return true;
                }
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
            aListaTiposEquipamiento = Persistencia.ListaTiposEquipamiento();
            return aListaTiposEquipamiento;
        }
        public TipoEquipamiento BuscarTipoEquipamiento(int pId)
        {
            ListarTiposEquipamiento();
            foreach (TipoEquipamiento unTipoEquipamiento in aListaTiposEquipamiento)
            {
                if (unTipoEquipamiento.Id == pId)
                {
                    return unTipoEquipamiento;
                }
            }
            return null;
        }
        public int ProximoIdTipoEquipamiento()
        {
            return Persistencia.ProximoTipoEquipamientoId();
        }
        public bool AltaTipoEquipamiento(TipoEquipamiento pTipoEquipamiento)
        {
            TipoEquipamiento ComparoTipoEquipamiento = BuscarTipoEquipamiento(pTipoEquipamiento.Id);
            if (ComparoTipoEquipamiento == null)
            {
                if (Persistencia.AltaTipoEquipamiento(pTipoEquipamiento))
                {
                    aListaTiposEquipamiento.Add(pTipoEquipamiento);
                    return true;
                }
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
                if (Persistencia.BajaTipoEquipamiento(pId))
                {
                    aListaTiposEquipamiento.Remove(TipoEquipamientoAEliminar);
                    return true;
                }
            }
            return false;
        }
        public bool ModificarTipoEquipamiento(int pId, string pNombre, string pDescripcion, string pCaracteristicas, bool pIndividualizado, int pCantidadDisponible, double pPrecioAlquiler)
        {
            int Cantidad = 0;
            foreach (Equipamiento equipo in ListarEquipamientos())
            {
                if (equipo.TipoEquipamiento.Id == pId)
                {
                    if (equipo.TipoEquipamiento.Individualizado != pIndividualizado)
                    {
                        throw new Exception("No puede cambiar la forma de administrar un tipo que ya tiene equipamiento registrado.");
                    }
                    if (!pIndividualizado)
                    {
                        if (equipo.Cantidad > pCantidadDisponible - Cantidad)
                        {
                            throw new Exception("La cantidad total no puede ser menor que la distribuida en los depósitos.");
                        }
                        Cantidad += equipo.Cantidad;
                    }
                }
            }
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
            aListaEquipamientos = Persistencia.ListaEquipamientos();
            return aListaEquipamientos;
        }
        public Equipamiento BuscarEquipamiento(int pId)
        {
            ListarEquipamientos();
            foreach (Equipamiento unEquipamiento in aListaEquipamientos)
            {
                if (unEquipamiento.Id == pId)
                {
                    return unEquipamiento;
                }
            }
            return null;
        }
        public int ProximoIdEquipamiento()
        {
            return Persistencia.ProximoEquipamientoId();
        }
        public bool AltaEquipamiento(Equipamiento pEquipamiento)
        {
            if (pEquipamiento.Deposito == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento válidos.");
            }
            if (pEquipamiento.TipoEquipamiento == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento válidos.");
            }
            TipoEquipamiento Tipo = BuscarTipoEquipamiento(pEquipamiento.TipoEquipamiento.Id);
            if (Tipo == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento existentes.");
            }
            if (BuscarDeposito(pEquipamiento.Deposito.Id) == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento existentes.");
            }
            if (pEquipamiento.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor que cero. Para una unidad individualizada debe ser uno.");
            }
            if (Tipo.Individualizado && pEquipamiento.Cantidad != 1)
            {
                throw new Exception("La cantidad debe ser mayor que cero. Para una unidad individualizada debe ser uno.");
            }
            int Distribuida = pEquipamiento.Cantidad;
            foreach (Equipamiento equipo in ListarEquipamientos())
            {
                if (equipo.Id != pEquipamiento.Id && equipo.Codigo == pEquipamiento.Codigo)
                {
                    throw new Exception("Ya existe un equipamiento con ese código.");
                }
                if (!Tipo.Individualizado && equipo.Id != pEquipamiento.Id && equipo.TipoEquipamiento.Id == Tipo.Id)
                {
                    if (equipo.Cantidad > Tipo.CantidadDisponible - Distribuida)
                    {
                        throw new Exception("La cantidad distribuida supera la cantidad total del tipo de equipamiento.");
                    }
                    Distribuida += equipo.Cantidad;
                }
            }
            if (!Tipo.Individualizado && Distribuida > Tipo.CantidadDisponible)
            {
                throw new Exception("La cantidad distribuida supera la cantidad total del tipo de equipamiento.");
            }
            Equipamiento ComparoEquipamiento = BuscarEquipamiento(pEquipamiento.Id);
            if (ComparoEquipamiento == null)
            {
                if (Persistencia.AltaEquipamiento(pEquipamiento))
                {
                    aListaEquipamientos.Add(pEquipamiento);
                    return true;
                }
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
                if (Persistencia.BajaEquipamiento(pId))
                {
                    aListaEquipamientos.Remove(EquipamientoAEliminar);
                    return true;
                }
            }
            return false;
        }
        public bool ModificarEquipamiento(int pId, string pCodigo, string pEstado, Deposito pDeposito, TipoEquipamiento pTipoEquipamiento, string pObservaciones, int pCantidad)
        {
            if (pDeposito == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento válidos.");
            }
            if (pTipoEquipamiento == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento válidos.");
            }
            TipoEquipamiento Tipo = BuscarTipoEquipamiento(pTipoEquipamiento.Id);
            if (Tipo == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento existentes.");
            }
            if (BuscarDeposito(pDeposito.Id) == null)
            {
                throw new Exception("Debe seleccionar un depósito y un tipo de equipamiento existentes.");
            }
            if (pCantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor que cero. Para una unidad individualizada debe ser uno.");
            }
            if (Tipo.Individualizado && pCantidad != 1)
            {
                throw new Exception("La cantidad debe ser mayor que cero. Para una unidad individualizada debe ser uno.");
            }
            int Distribuida = pCantidad;
            foreach (Equipamiento equipo in ListarEquipamientos())
            {
                if (equipo.Id != pId && equipo.Codigo == pCodigo)
                {
                    throw new Exception("Ya existe un equipamiento con ese código.");
                }
                if (!Tipo.Individualizado && equipo.Id != pId && equipo.TipoEquipamiento.Id == Tipo.Id)
                {
                    if (equipo.Cantidad > Tipo.CantidadDisponible - Distribuida)
                    {
                        throw new Exception("La cantidad distribuida supera la cantidad total del tipo de equipamiento.");
                    }
                    Distribuida += equipo.Cantidad;
                }
            }
            if (!Tipo.Individualizado && Distribuida > Tipo.CantidadDisponible)
            {
                throw new Exception("La cantidad distribuida supera la cantidad total del tipo de equipamiento.");
            }
            Equipamiento Actual = BuscarEquipamiento(pId);
            if (Actual != null)
            {
                List<Contratacion> contrataciones = ListarContrataciones();
                foreach (Contratacion contrato in contrataciones)
                {
                    foreach (LineaContratacion linea in contrato.LineasContratacion)
                    {
                        if (linea.Equipamiento.Id == pId && Actual.TipoEquipamiento.Id != Tipo.Id)
                        {
                            throw new Exception("No puede cambiar el tipo de un equipamiento que tiene contrataciones registradas.");
                        }
                    }
                }
                DateTime UltimaFecha = DateTime.Now;
                foreach (Contratacion contrato in contrataciones)
                {
                    if (contrato.FechaFin > UltimaFecha)
                    {
                        UltimaFecha = contrato.FechaFin;
                    }
                }
                int Comprometida = CantidadComprometida(Actual, DateTime.Now, UltimaFecha, 0, contrataciones);
                if (Comprometida > pCantidad)
                {
                    throw new Exception("La cantidad no puede ser menor que la comprometida en contrataciones pendientes.");
                }
            }
            Equipamiento EquipamientoAModificar = BuscarEquipamiento(pId);
            if (EquipamientoAModificar != null)
            {
                if (BuscarDeposito(pDeposito.Id) == null)
                {
                    return false;
                }
                if (BuscarTipoEquipamiento(pTipoEquipamiento.Id) == null)
                {
                    return false;
                }
                if (Persistencia.ModificarEquipamiento(pId, pCodigo, pEstado, pDeposito, pTipoEquipamiento, pObservaciones, pCantidad))
                {
                    EquipamientoAModificar.Codigo = pCodigo;
                    EquipamientoAModificar.Cantidad = pCantidad;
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
            aListaEventos = Persistencia.ListaEventos();
            return aListaEventos;
        }
        public Evento BuscarEvento(int pId)
        {
            ListarEventos();
            foreach (Evento unEvento in aListaEventos)
            {
                if (unEvento.Id == pId)
                {
                    return unEvento;
                }
            }
            return null;
        }
        public int ProximoIdEvento()
        {
            return Persistencia.ProximoEventoId();
        }
        public bool AltaEvento(Evento pEvento)
        {
            Evento ComparoEvento = BuscarEvento(pEvento.Id);
            if (ComparoEvento == null)
            {
                if (Persistencia.AltaEvento(pEvento))
                {
                    aListaEventos.Add(pEvento);
                    return true;
                }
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
                if (Persistencia.BajaEvento(pId))
                {
                    aListaEventos.Remove(EventoAEliminar);
                    return true;
                }
            }
            return false;
        }
        public bool ModificarEvento(int pId, string pNombre, string pTipo, DateTime pFecha, string pUbicacion, string pHoraInicio, string pHoraFin, int pCantAsistentes)
        {
            Evento EventoAModificar = BuscarEvento(pId);
            if (EventoAModificar != null)
            {
                foreach (Contratacion unaContratacion in ListarContrataciones())
                {
                    DateTime FechaEvento = DateTime.Parse(pFecha.ToShortDateString());
                    DateTime FechaInicio = DateTime.Parse(unaContratacion.FechaInicio.ToShortDateString());
                    DateTime FechaFin = DateTime.Parse(unaContratacion.FechaFin.ToShortDateString());
                    if (unaContratacion.Evento.Id == pId)
                    {
                        if (FechaEvento < FechaInicio)
                        {
                            throw new Exception("La nueva fecha del evento queda fuera del período de una contratación registrada.");
                        }
                        if (FechaEvento > FechaFin)
                        {
                            throw new Exception("La nueva fecha del evento queda fuera del período de una contratación registrada.");
                        }
                    }
                }
                if (Persistencia.ModificarEvento(pId, pNombre, pTipo, pFecha, pUbicacion, pHoraInicio, pHoraFin, pCantAsistentes))
                {
                    EventoAModificar.Nombre = pNombre;
                    EventoAModificar.Tipo = pTipo;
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
            aListaContrataciones = Persistencia.ListaContrataciones();
            return aListaContrataciones;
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
            ListarContrataciones();
            foreach (Contratacion unaContratacion in aListaContrataciones)
            {
                if (unaContratacion.Id == pId)
                {
                    return unaContratacion;
                }
            }
            return null;
        }
        public int ProximoIdContratacion()
        {
            return Persistencia.ProximoContratacionId();
        }
        public bool AltaContratacion(Contratacion pContratacion)
        {
            if (pContratacion.Cliente == null)
            {
                throw new Exception("Debe seleccionar un cliente y un evento existentes.");
            }
            if (pContratacion.Evento == null)
            {
                throw new Exception("Debe seleccionar un cliente y un evento existentes.");
            }
            Contratacion ComparoContratacion = BuscarContratacion(pContratacion.Id);
            if (ComparoContratacion == null)
            {
                DateTime FechaInicio = DateTime.Parse(pContratacion.FechaInicio.ToShortDateString());
                DateTime FechaFin = DateTime.Parse(pContratacion.FechaFin.ToShortDateString());
                if (FechaFin < FechaInicio)
                {
                    throw new Exception("La fecha de fin del alquiler no puede ser anterior a la fecha de inicio.");
                }
                Cliente unCliente = BuscarCliente(pContratacion.Cliente.Id);
                if (unCliente == null)
                {
                    throw new Exception("Debe seleccionar un cliente existente y activo.");
                }
                if (!unCliente.Activo)
                {
                    throw new Exception("Debe seleccionar un cliente existente y activo.");
                }
                Evento unEvento = BuscarEvento(pContratacion.Evento.Id);
                if (unEvento == null)
                {
                    throw new Exception("Debe seleccionar un evento existente.");
                }
                DateTime FechaEvento = DateTime.Parse(unEvento.Fecha.ToShortDateString());
                if (FechaEvento < FechaInicio)
                {
                    throw new Exception("La fecha del evento debe estar dentro del período de alquiler.");
                }
                if (FechaEvento > FechaFin)
                {
                    throw new Exception("La fecha del evento debe estar dentro del período de alquiler.");
                }
                if (pContratacion.LineasContratacion != null && pContratacion.LineasContratacion.Any())
                {
                    List<Equipamiento> equipamientos = ListarEquipamientos();
                    List<int> equiposAgregados = new List<int>();
                    foreach (LineaContratacion unaLinea in pContratacion.LineasContratacion)
                    {
                        if (unaLinea == null)
                        {
                            throw new Exception("Debe seleccionar un equipamiento existente para cada línea.");
                        }
                        if (unaLinea.Equipamiento == null)
                        {
                            throw new Exception("Debe seleccionar un equipamiento existente para cada línea.");
                        }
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

                        unaLinea.Equipamiento = unEquipamiento;
                        equiposAgregados.Add(unEquipamiento.Id);
                    }
                    if (pContratacion.EstadoSolicitud == "Aprobada")
                    {
                        ValidarDisponibilidadContratacion(pContratacion);
                    }
                    double Total = 0;
                    int IdLinea = Persistencia.ProximoLineaContratacionId();
                    foreach (LineaContratacion unaLinea in pContratacion.LineasContratacion)
                    {
                        unaLinea.Id = IdLinea;
                        unaLinea.Precio = unaLinea.Equipamiento.TipoEquipamiento.PrecioAlquiler;
                        unaLinea.SubTotal = unaLinea.Precio * unaLinea.Cantidad;

                        Total += unaLinea.SubTotal;

                        IdLinea += 1;
                    }
                    pContratacion.Cliente = unCliente;
                    pContratacion.Evento = unEvento;
                    pContratacion.Total = Total;
                    if (Persistencia.AltaContratacion(pContratacion))
                    {
                        aListaContrataciones.Add(pContratacion);
                        LimpiarLineasContratacion();
                        return true;
                    }
                }
                else
                {
                    throw new Exception("Debe agregar al menos un equipamiento a la contratación.");
                }
            }
            return false;
        }
        public bool BajaContratacion(int pId)
        {
            Contratacion ContratacionAEliminar = BuscarContratacion(pId);
            if (ContratacionAEliminar != null)
            {
                if (Persistencia.BajaContratacion(pId))
                {
                    aListaContrataciones.Remove(ContratacionAEliminar);
                    return true;
                }
            }
            return false;
        }
        public bool ModificarEstadoSolicitud(int pId, string pEstadoSolicitud)
        {
            Contratacion ContratacionAModificar = BuscarContratacion(pId);
            if (ContratacionAModificar != null)
            {
                if (pEstadoSolicitud == "Aprobada")
                {
                    ValidarDisponibilidadContratacion(ContratacionAModificar);
                }
                if (Persistencia.ModificarEstadoSolicitud(pId, pEstadoSolicitud))
                {
                    ContratacionAModificar.EstadoSolicitud = pEstadoSolicitud;
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region Disponibilidad

        private void ValidarDisponibilidadContratacion(Contratacion pContratacion)
        {
            Cliente unCliente = BuscarCliente(pContratacion.Cliente.Id);
            if (unCliente == null)
            {
                throw new Exception("Debe seleccionar un cliente existente y activo.");
            }
            if (!unCliente.Activo)
            {
                throw new Exception("Debe seleccionar un cliente existente y activo.");
            }
            if (DateTime.Parse(pContratacion.FechaFin.ToShortDateString()) < DateTime.Parse(pContratacion.FechaInicio.ToShortDateString()))
            {
                throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
            }
            if (pContratacion.LineasContratacion != null && pContratacion.LineasContratacion.Any())
            {
                List<Equipamiento> equipos = ListarEquipamientos();
                List<Contratacion> contrataciones = aListaContrataciones;
                foreach (LineaContratacion unaLinea in pContratacion.LineasContratacion)
                {
                    Equipamiento equipo = null;
                    foreach (Equipamiento unEquipo in equipos)
                    {
                        if (unEquipo.Id == unaLinea.Equipamiento.Id)
                        {
                            equipo = unEquipo;
                        }
                    }
                    if (equipo == null)
                    {
                        throw new Exception("Uno de los equipamientos seleccionados no existe.");
                    }
                    int Disponible = CantidadDisponibleEquipamiento(equipo, pContratacion.FechaInicio, pContratacion.FechaFin, pContratacion.Id, contrataciones);
                    int CantidadSolicitada = 0;
                    foreach (LineaContratacion linea in pContratacion.LineasContratacion)
                    {
                        if (linea.Equipamiento.Id == equipo.Id)
                        {
                            if (linea.Cantidad > Disponible - CantidadSolicitada)
                            {
                                throw new Exception("No hay suficiente disponibilidad para " + equipo.Codigo + " en las fechas seleccionadas. Disponible: " + Disponible);
                            }
                            CantidadSolicitada += linea.Cantidad;
                        }
                    }
                    if (CantidadSolicitada > Disponible)
                    {
                        throw new Exception("No hay suficiente disponibilidad para " + equipo.Codigo + " en las fechas seleccionadas. Disponible: " + Disponible);
                    }
                }
            }
            else
            {
                throw new Exception("Debe agregar al menos un equipamiento a la contratación.");
            }
        }

        public int CantidadDisponibleEquipamiento(Equipamiento pEquipo, DateTime pDesde, DateTime pHasta, int pExcluirId, List<Contratacion> pContrataciones)
        {
            if (DateTime.Parse(pHasta.ToShortDateString()) < DateTime.Parse(pDesde.ToShortDateString()))
            {
                throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
            }
            if (pEquipo.Estado != "Disponible")
            {
                return 0;
            }
            int Total = pEquipo.Cantidad;
            if (pEquipo.TipoEquipamiento.Individualizado)
            {
                Total = 1;
            }
            int Comprometida = CantidadComprometida(pEquipo, pDesde, pHasta, pExcluirId, pContrataciones);
            if (Comprometida >= Total)
            {
                return 0;
            }
            return Total - Comprometida;
        }

        public int CantidadComprometida(Equipamiento pEquipo, DateTime pDesde, DateTime pHasta, int pExcluirId, List<Contratacion> pContrataciones)
        {
            if (DateTime.Parse(pHasta.ToShortDateString()) < DateTime.Parse(pDesde.ToShortDateString()))
            {
                throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
            }
            DateTime Desde = DateTime.Parse(pDesde.ToShortDateString());
            DateTime Hasta = DateTime.Parse(pHasta.ToShortDateString());
            int Maxima = 0;
            foreach (Contratacion candidata in pContrataciones)
            {
                DateTime Inicio = DateTime.Parse(candidata.FechaInicio.ToShortDateString());
                DateTime Fin = DateTime.Parse(candidata.FechaFin.ToShortDateString());
                if (candidata.Id != pExcluirId && candidata.EstadoSolicitud == "Aprobada" && Inicio <= Hasta && Fin >= Desde)
                {
                    DateTime Fecha = Inicio;
                    if (Fecha < Desde)
                    {
                        Fecha = Desde;
                    }
                    int Cantidad = 0;
                    foreach (Contratacion unaContratacion in pContrataciones)
                    {
                        DateTime FechaInicio = DateTime.Parse(unaContratacion.FechaInicio.ToShortDateString());
                        DateTime FechaFin = DateTime.Parse(unaContratacion.FechaFin.ToShortDateString());
                        if (unaContratacion.Id != pExcluirId && unaContratacion.EstadoSolicitud == "Aprobada" && FechaInicio <= Fecha && FechaFin >= Fecha)
                        {
                            foreach (LineaContratacion linea in unaContratacion.LineasContratacion)
                            {
                                if (linea.Equipamiento.Id == pEquipo.Id)
                                {
                                    Cantidad += linea.Cantidad;
                                }
                            }
                        }
                    }
                    if (Cantidad > Maxima)
                    {
                        Maxima = Cantidad;
                    }
                }
            }
            return Maxima;
        }

        #endregion

        #region Reportes

        public List<Contratacion> ListarContratacionesXFecha(DateTime pDesde, DateTime pHasta)
        {
            if (DateTime.Parse(pHasta.ToShortDateString()) < DateTime.Parse(pDesde.ToShortDateString()))
            {
                throw new Exception("La fecha hasta no puede ser anterior a la fecha desde.");
            }
            DateTime Desde = DateTime.Parse(pDesde.ToShortDateString());
            DateTime Hasta = DateTime.Parse(pHasta.ToShortDateString());
            List<Contratacion> lista = new List<Contratacion>();
            foreach (Contratacion unaContratacion in ListarContrataciones())
            {
                DateTime Fecha = DateTime.Parse(unaContratacion.Fecha.ToShortDateString());
                if (unaContratacion.EstadoSolicitud == "Aprobada" && Fecha >= Desde && Fecha <= Hasta)
                {
                    lista.Add(unaContratacion);
                }
            }
            return lista;
        }
        public List<Contratacion> ListarContratacionesXCliente(int pIdCliente, DateTime pDesde, DateTime pHasta)
        {
            List<Contratacion> lista = new List<Contratacion>();
            foreach (Contratacion unaContratacion in ListarContratacionesXFecha(pDesde, pHasta))
            {
                if (unaContratacion.Cliente.Id == pIdCliente)
                {
                    lista.Add(unaContratacion);
                }
            }
            return lista;
        }
        public double CantidadAlquiladaTipo(int pIdTipo, List<Contratacion> pContrataciones)
        {
            double Cantidad = 0;
            foreach (Contratacion unaContratacion in pContrataciones)
            {
                foreach (LineaContratacion unaLinea in unaContratacion.LineasContratacion)
                {
                    if (unaLinea.Equipamiento.TipoEquipamiento.Id == pIdTipo)
                    {
                        Cantidad += unaLinea.Cantidad;
                    }
                }
            }
            return Cantidad;
        }
        public int CantidadContratacionesTipo(int pIdTipo, List<Contratacion> pContrataciones)
        {
            int Cantidad = 0;
            foreach (Contratacion unaContratacion in pContrataciones)
            {
                bool Encontrado = false;
                foreach (LineaContratacion unaLinea in unaContratacion.LineasContratacion)
                {
                    if (unaLinea.Equipamiento.TipoEquipamiento.Id == pIdTipo)
                    {
                        Encontrado = true;
                    }
                }
                if (Encontrado)
                {
                    Cantidad += 1;
                }
            }
            return Cantidad;
        }
        #endregion

        public void CargarListas()
        {
            ListarClientes();
            ListarDepositos();
            ListarTiposEquipamiento();
            ListarEquipamientos();
            ListarEventos();
            ListarContrataciones();
        }
    }
}
