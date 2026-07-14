namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class ObukaRadionicaDto
    {
        public int IdObuke { get; set; }

        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public string Tema { get; set; } = string.Empty;

        public DateTime DatumOd { get; set; }

        public DateTime DatumDo { get; set; }

        public string? Materijali { get; set; }

        public string? Evaluacija { get; set; }
    }

    public class ObukaRadionicaUpsertDto
    {
        public int IdProjekta { get; set; }

        public string Tema { get; set; } = string.Empty;

        public DateTime DatumOd { get; set; }

        public DateTime DatumDo { get; set; }

        public string? Materijali { get; set; }

        public string? Evaluacija { get; set; }
    }
}