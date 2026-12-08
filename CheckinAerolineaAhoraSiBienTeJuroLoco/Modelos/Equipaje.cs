using System;
using System.Collections.Generic;
using System.Text;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos.Exceptions;

namespace CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos
{
    public class Equipaje
    {
        private double _pesoKg;
        public Equipaje(double pesoKg, int id = 0)
        {
            // El peso debe ser mayor que cero.
            if (pesoKg <= 0)
            {
                throw new DatosInvalidosException("PesoKg", "El peso del equipaje debe ser mayor a cero.");
            }
            Id = id;
            _pesoKg = pesoKg;
        }
        public int Id { get; set; }

        public double PesoKg { get { return _pesoKg; } }
    }
}
