namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions
{
    public class EquipajeException : Exception
    {
        public EquipajeException(string mensaje) : base(mensaje) { }
    }

    public class PesoExcedidoException : EquipajeException
    {
        // Guarda el peso recibido y el límite permitido.
        public double PesoActual { get; }
        public double PesoMaximo { get; }
        public int NroItem { get; }
        
        public PesoExcedidoException(double pesoActual, double pesoMaximo, int nroItem)
            : base($"Peso excedido: {pesoActual}kg para el item {nroItem} supera el límite de {pesoMaximo}kg para este vuelo.")
        {
            PesoActual = pesoActual;
            PesoMaximo = pesoMaximo;
            NroItem = nroItem;
        }
    }

    public class CantidadExcedidaException : EquipajeException
    {
        public int CantidadActual { get; }
        public int CantidadMaxima { get; }
        public string TipoTarifa { get; }

        public CantidadExcedidaException(int cantidadActual, int cantidadMaxima, string tipoTarifa)
            : base($"Cantidad excedida: no se puede agregar el item {cantidadActual}. La tarifa '{tipoTarifa}' permite un máximo de {cantidadMaxima} equipaje(s).")
        {
            CantidadActual = cantidadActual;
            CantidadMaxima = cantidadMaxima;
            TipoTarifa = tipoTarifa;
        }
    }

    public class SinPasajeException : EquipajeException
    {
        public SinPasajeException()
            : base("El pasajero debe tener un pasaje asignado antes de poder cargar equipaje.")
        {
        }
    }
}
