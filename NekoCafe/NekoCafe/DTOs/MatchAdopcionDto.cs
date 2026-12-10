namespace NekoCafe.DTOs
{
    public class MatchRequestDto
    {
        public string? SexoPreferido { get; set; }
        public string? EtapaEdad { get; set; }
        public bool TieneOtrosGatos { get; set; }
        public bool HayNinosEnCasa { get; set; }
        public bool BuscaCalma { get; set; }
    }

    public class MatchAdopcionDto
    {
        public int IdGato { get; set; }
        public string Nombre { get; set; } = "";
        public string RazaNombre { get; set; } = "";
        public int Compatibilidad { get; set; }
        public string Motivo { get; set; } = "";
    }
}