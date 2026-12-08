using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests;

namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Services
{
    public class EquipajeService
    {
        private readonly IPasajeroRepository repositorio;

        public EquipajeService(IPasajeroRepository repositorio)
        {
            // Guarda el repositorio para consultar y actualizar pasajeros.
            this.repositorio = repositorio;
        }

        public List<Equipaje>? ObtenerEquipajes(int idPasajero)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idPasajero);
            if (pasajero == null)
            {
                return null;
            }
            return pasajero.getEquipajes();
        }

        public (bool exito, string mensaje) AgregarEquipaje(int idPasajero, EquipajeRequest datos)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idPasajero);
            if (pasajero == null)
            {
                return (false, "Error al agregar el equipaje a un pasajero inexistente.");
            }

            try
            {
                if (pasajero.Pasaje == null)
                {
                    throw new SinPasajeException();
                }

                List<Equipaje> existentes = pasajero.getEquipajes();
                int cantidadMaxima = obtenerCantidadEquipaje(pasajero.Pasaje.TipoTarifa);
                int nroItem = existentes.Count + 1;

                // Comprueba que no se exceda la cantidad permitida.
                if (nroItem > cantidadMaxima)
                {
                    throw new CantidadExcedidaException(nroItem, cantidadMaxima, pasajero.Pasaje.TipoTarifa);
                }

                // Asignar un nuevo Id autoincremental
                int nuevoId = existentes.Count > 0 ? existentes.Max(e => e.Id) + 1 : 1;

                Equipaje nuevo = new Equipaje(datos.PesoKg, nuevoId);
                verificarPesoEquipaje(nuevo.PesoKg, nroItem, pasajero.Pasaje.TipoVuelo);

                pasajero.agregarEquipaje(nuevo);
            }
            catch (DatosInvalidosException ex)
            {
                return (false, ex.Message);
            }
            catch (EquipajeException ex)
            {
                return (false, ex.Message);
            }

            bool exito = repositorio.Actualizar(pasajero);
            if (!exito)
            {
                return (false, "Error al actualizar el pasajero con el nuevo equipaje.");
            }
            return (true, "Equipaje agregado correctamente al pasajero.");
        }

        public (bool exito, string mensaje) EliminarEquipaje(int idPasajero, int idEquipaje)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idPasajero);
            if (pasajero == null)
            {
                return (false, "No existe un pasajero con el ID proporcionado.");
            }

            Equipaje? equipajeAEliminar = pasajero.getEquipajes().FirstOrDefault(e => e.Id == idEquipaje);
            if (equipajeAEliminar == null)
            {
                return (false, $"No se encontró un equipaje con el ID {idEquipaje} para este pasajero.");
            }

            pasajero.getEquipajes().Remove(equipajeAEliminar);
            bool exito = repositorio.Actualizar(pasajero);
            if (!exito)
            {
                return (false, "Error al eliminar el equipaje del pasajero.");
            }
            return (true, "Equipaje eliminado correctamente.");
        }

        public int obtenerCantidadEquipaje(string tipoTarifa)
        {
            switch (tipoTarifa.ToUpper())
            {
                case "P":
                case "B":
                    return 1;
                case "F":
                    return 2;
                default: //PE
                    return 3;
            }
        }

        public void verificarPesoEquipaje(double pesoEquipaje, int nroItem, string tipoVuelo)
        {
            double pesoLimite;

            if (nroItem == 1)
            {
                //Primer item: 8kg Nacional, 10kg Internacional
                pesoLimite = (tipoVuelo == "N") ? 8.0 : 10.0;
            }
            else
            {
                //Items 2 y 3: 15kg Nacional, 23kg Internacional
                pesoLimite = (tipoVuelo == "N") ? 15.0 : 23.0;
            }

            if (pesoEquipaje > pesoLimite)
            {
                throw new PesoExcedidoException(pesoEquipaje, pesoLimite, nroItem);
            }
        }
    }
}

