
namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Requests
{
    public class PasajeRequest
    {
        // Datos enviados por el cliente para crear un pasaje.
        public string? TipoVuelo { get; set; }
        public string? TipoTarifa { get; set; }
        public string? NroVuelo { get; set; }
    }
}
