using System;
using System.Text.Json.Serialization;

namespace NekoCafe.DTOs
{
    public class GatoDto
    {
        public int IdGato { get; set; }
        public string Nombre { get; set; } = "";
        public int IdRaza { get; set; }

        [JsonPropertyName("razaNombre")]
        public string Raza { get; set; } = "";

        public string? ImagenRuta { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Sexo { get; set; } = "";
        public string Estado { get; set; } = "";
        public DateTime FechaIngreso { get; set; }

        private int? _edadMeses;
        [JsonIgnore]
        public int EdadMeses
        {
            get
            {
                if (_edadMeses.HasValue) return _edadMeses.Value;
                if (!FechaNacimiento.HasValue) return 0;
                var hoy = DateTime.Today;
                int meses = ((hoy.Year - FechaNacimiento.Value.Year) * 12) + hoy.Month - FechaNacimiento.Value.Month;
                if (hoy.Day < FechaNacimiento.Value.Day) meses--;
                return meses < 0 ? 0 : meses;
            }
            set => _edadMeses = value;
        }

        [JsonIgnore]
        public string Temperamento { get; set; } = "";
    }
}