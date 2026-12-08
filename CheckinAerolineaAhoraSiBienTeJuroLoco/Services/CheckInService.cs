using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests;

namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Services
{
    public class CheckInService
    {
        private readonly IPasajeroRepository repositorio;

        public CheckInService(IPasajeroRepository repositorio)
        {
            // Guarda el repositorio para consultar y actualizar pasajeros.
            this.repositorio = repositorio;
        }


        public Pasaje? ObtenerPasaje(int idpasajero)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idpasajero);
            if (pasajero == null)
            {
                return null;
            }
            return pasajero.Pasaje;
        }

        public (bool exito, string mensaje) AgregarPasaje(int idpasajero, PasajeRequest datos)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idpasajero);
            if (pasajero == null)
            {
                return (false, "Error al agregar el pasaje a un pasajero inexistente.");
            }
            // Valida y crea los datos del pasaje.
            Pasaje nuevo;
            try
            {
                nuevo = new Pasaje(
                    datos.TipoVuelo ?? string.Empty,
                    datos.TipoTarifa ?? string.Empty,
                    datos.NroVuelo ?? string.Empty
                );
            }
            catch (DatosInvalidosException ex)
            {
                return (false, ex.Message);
            }

            pasajero.Pasaje = nuevo;
            bool exito = repositorio.Actualizar(pasajero);
            if (!exito)
            {
                return (false, "Error al actualizar el pasajero con el nuevo pasaje.");
            }
            return (true, "Pasaje agregado correctamente al pasajero.");
        }

        public (bool exito, string mensaje) EliminarPasaje(int idpasajero)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idpasajero);
            if (pasajero == null)
            {
                return (false, "No existe un pasajero con el ID proporcionado.");
            }
            if (pasajero.Pasaje == null)
            {
                return (false, "El pasajero no tiene un pasaje asignado.");
            }

            pasajero.Pasaje = null;
            pasajero.getEquipajes().Clear();
            bool exito = repositorio.Actualizar(pasajero);
            if (!exito)
            {
                return (false, "Error al eliminar el pasaje del pasajero.");
            }
            return (true, "Pasaje eliminado correctamente.");
        }
    }
}
