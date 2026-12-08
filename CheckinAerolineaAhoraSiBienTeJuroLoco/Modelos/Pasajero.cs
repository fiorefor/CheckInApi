using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions;

namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos
{
    public class Pasajero
    {
        // Datos principales del pasajero.
        private string _nombre;
        private string _apellido;
        private string _documento;
        private string _pasajeroFrecuente;
        private List<Equipaje> _equipajes = new List<Equipaje>();

        // Definición del constructor
        public Pasajero(string nombre,
                        string apellido,
                        string documento,
                        string pasajeroFrecuente,
                        int id = 0)
        {
            if (string.IsNullOrWhiteSpace(documento))
            {
                throw new DatosInvalidosException(
                    "Documento", "El documento no puede estar vacío."
                    );
            }
            if (string.IsNullOrWhiteSpace(nombre))
            {
                // Informa que el nombre recibido no es válido.
                throw new DatosInvalidosException(
                    "Nombre", "El nombre no puede estar vacío."
                    );
            }
            Id = id;
            _nombre = nombre;
            _apellido = apellido;
            _documento = documento;
            _pasajeroFrecuente = pasajeroFrecuente;
        }

        // Definición de propiedades

        public Pasaje? Pasaje { get; set; }

        public int Id { get; set; }

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (value != String.Empty)
                {
                    _nombre = value;
                }
            }
        }

        public string Apellido
        {
            get { return _apellido; }
            set
            {
                // Validación para que no se pueda asignar un valor vacío
                if (value != String.Empty)
                {
                    _apellido = value;
                }
            }
        }

        public string Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        public string PasajeroFrecuente
        {
            get { return _pasajeroFrecuente; }
            set { _pasajeroFrecuente = value; }
        }

        public List<Equipaje> Equipajes
        {
            get { return _equipajes; }
        }

        public List<Equipaje> getEquipajes()
        {
            return _equipajes;
        }

        public void agregarEquipaje(Equipaje unEquipaje)
        {
            _equipajes.Add(unEquipaje);
        }

        // Sobrescribe el método ToString() base de C# para definir cómo se convierte el Pasajero en una línea de texto.
        public override string ToString()
        {
            // Crea una variable de texto vacía donde se irán acumulando todas las valijas del pasajero.
            string equipajesStr = "";

            // Recorre uno por uno los objetos Equipaje guardados en la lista privada _equipajes.
            foreach (Equipaje eq in _equipajes)
            {
                // Si ya se cargó al menos una valija antes, agrega un ';' para separarla de la siguiente.
                if (equipajesStr != "") equipajesStr += ";";

                // Concatena el Id y el PesoKg de la valija actual unidos por ':' (ejemplo: "1:15.5").
                equipajesStr += $"{eq.Id}:{eq.PesoKg}";
            }

            // Arma una única línea uniendo todos los datos del pasajero, su pasaje y sus equipajes separados por '|'.
            // El operador '?.' evita errores si Pasaje es null; si no tiene pasaje, deja espacios vacíos entre las '|'.
            return $"{Id}|{Nombre}|{Apellido}|{Documento}|{PasajeroFrecuente}" +
                   $"|{Pasaje?.TipoVuelo}|{Pasaje?.TipoTarifa}|{Pasaje?.NroVuelo}|{equipajesStr}";
        }

        // Método estático (se invoca con Pasajero.FromString(...) sin crear un objeto previo) que reconstruye un Pasajero desde texto.
        public static Pasajero FromString(string linea)
        {
            // Corta la línea cada vez que aparece '|' y guarda cada trozo en un arreglo de strings.
            string[] partes = linea.Split('|');

            // Toma el primer elemento del arreglo (índice 0) y lo convierte de texto a entero para obtener el Id.
            int id = int.Parse(partes[0]);

            // Crea el objeto Pasajero con nombre (1), apellido (2), documento (3), pasajero frecuente (4) y el id.
            Pasajero pasajero = new Pasajero(partes[1], partes[2], partes[3], partes[4], id);

            // Comprueba que existan los índices del pasaje y que TipoVuelo (5), TipoTarifa (6) y NroVuelo (7) no estén vacíos.
            if (partes.Length > 5 && !string.IsNullOrWhiteSpace(partes[5]) 
                                  && !string.IsNullOrWhiteSpace(partes[6]) 
                                  && !string.IsNullOrWhiteSpace(partes[7]))
            {
                // Si tiene datos de pasaje, instancia un nuevo objeto Pasaje y se lo asigna al pasajero.
                pasajero.Pasaje = new Pasaje(partes[5], partes[6], partes[7]);
            }

            // Comprueba que exista el índice 8 (la sección de equipajes) y que contenga texto.
            if (partes.Length > 8 && !string.IsNullOrWhiteSpace(partes[8]))
            {
                // Separa la cadena de equipajes por ';' para obtener un arreglo con cada valija (ej: ["1:15.5", "2:20"]).
                string[] equipajes = partes[8].Split(';');

                // Recorre cada valija individual del arreglo.
                foreach (string item in equipajes)
                {
                    // Divide la valija usando ':' para separar su Id (índice 0) de su Peso (índice 1).
                    string[] datos = item.Split(':');

                    // Convierte el Id de la valija de texto a número entero.
                    int idEq = int.Parse(datos[0]);

                    // Convierte el peso de la valija de texto a número decimal (double).
                    double peso = double.Parse(datos[1]);

                    // Crea el objeto Equipaje con esos valores y lo añade a la lista interna del pasajero.
                    pasajero.agregarEquipaje(new Equipaje(peso, idEq));
                }
            }

            // Devuelve el objeto Pasajero ya armado con todos sus datos, su pasaje y sus valijas.
            return pasajero;
        }
    }
}
