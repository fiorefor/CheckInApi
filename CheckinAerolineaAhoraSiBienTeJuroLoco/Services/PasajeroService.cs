using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests;

namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Services
{
    public class PasajeroService
    {
        private readonly IPasajeroRepository repositorio;

        public PasajeroService(IPasajeroRepository repositorio)
        {
            // Guarda el repositorio para usarlo en las operaciones.
            this.repositorio = repositorio;
        }

        public List<Pasajero> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Pasajero? ObtenerPorDocumento(string documento)
        {
            return repositorio.ObtenerPorDocumento(documento);
        }

        public Pasajero? ObtenerPorId(int id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public (bool exito, string mensaje) Agregar(PasajeroRequest pasajero)
        {
            string documento = pasajero.Documento ?? string.Empty;
            // Crea el pasajero con los datos recibidos.
            Pasajero nuevoPasajero;
            try
            {
                nuevoPasajero = new Pasajero(
                    pasajero.Nombre ?? string.Empty,
                    pasajero.Apellido ?? string.Empty,
                    documento,
                    pasajero.PasajeroFrecuente ?? string.Empty
                );
            }
            catch (DatosInvalidosException ex)
            {
                return (false, $"Error al crear el pasajero: {ex.Message}");
            }
            ;

            // Evita agregar dos pasajeros con el mismo documento.
            if (repositorio.ObtenerPorDocumento(documento) != null)
            {
                return (false, "Ya existe un pasajero con el mismo documento.");
            }

            bool exito = repositorio.Agregar(nuevoPasajero);
            if (!exito)
            {
                return (false, "Error al agregar el pasajero al repositorio.");
            }
            return (true, "Pasajero agregado exitosamente.");
        }

        public (bool exito, string mensaje) Actualizar(int Id, PasajeroRequest pasajero)
        {
            Pasajero? pasajero1Existente = repositorio.ObtenerPorId(Id);
            if (pasajero1Existente == null)
            {
                return (false, "No existe un pasajero con el ID proporcionado.");
            }

            string documento = pasajero.Documento ?? string.Empty;
            // Comprueba que el documento no pertenezca a otro pasajero.
            Pasajero? documentoExistente = repositorio.ObtenerPorDocumento(documento);
            if (documentoExistente != null && documentoExistente?.Id != Id)
            {
                return (false, "Ya existeun pasajero con el documento proporcionado.");
            }

            Pasajero pasajeroActualizado;
            try
            {
                pasajeroActualizado = new Pasajero(
                    pasajero.Nombre ?? string.Empty,
                    pasajero.Apellido ?? string.Empty,
                    documento,
                    pasajero.PasajeroFrecuente ?? string.Empty,
                    Id
                );
            }
            catch (DatosInvalidosException ex)
            {
                return (false, $"Error al actualizar el pasajero: {ex.Message}");
            }

            // Conserva el pasaje y los equipajes del pasajero.
            pasajeroActualizado.Pasaje = pasajero1Existente.Pasaje;
            foreach (Equipaje eq in pasajero1Existente.getEquipajes())
            {
                pasajeroActualizado.agregarEquipaje(eq);
            }

            bool exito = repositorio.Actualizar(pasajeroActualizado);
            if (!exito)
            {
                return (false, "Error al actualizar el pasajero en el repositorio.");
            }
            return (true, "Pasajero actualizado exitosamente.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            if (repositorio.ObtenerPorId(id) == null)
            {
                return (false, "No existe un pasajero con el ID proporcionado.");
            }

            bool exito = repositorio.Eliminar(id);
            if (!exito)
            {
                return (false, "Error al eliminar el pasajero del repositorio.");
            }
            return (true, "Pasajero eliminado exitosamente.");
        }

    }
}
