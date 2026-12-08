namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions
{
    public class DatosException : Exception
    {
        public DatosException(string mensaje) : base(mensaje) { }
    }

    public class DatosInvalidosException : DatosException
    {
        // Indica qué campo falló y cuál fue el problema.
        public string Campo { get; }
        public string Error { get; }

        public DatosInvalidosException(string campo, string error)
            : base($"El campo {campo} tiene un error: {error}")
        {
            Campo = campo;
            Error = error;
        }
    }
}
