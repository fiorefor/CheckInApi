namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests
{
    public class PasajeroRequest
    {
        // Datos enviados por el cliente para crear o actualizar un pasajero.
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Documento { get; set; }
        public string? PasajeroFrecuente { get; set; }
    }
}
