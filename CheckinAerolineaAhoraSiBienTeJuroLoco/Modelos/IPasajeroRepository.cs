namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos
{
    public interface IPasajeroRepository
    {
        // Operaciones disponibles para trabajar con pasajeros.
        List<Pasajero> ObtenerTodos();
        Pasajero? ObtenerPorId(int Id); // nullable
        Pasajero? ObtenerPorDocumento(string documento); //nullable 
        bool Agregar(Pasajero pasajero);
        bool Actualizar(Pasajero pasajero);
        bool Eliminar(int id);
    }
}
