namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class IndikatorProjektaDto
    {
        public int IdIndikatora { get; set; }

        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public decimal? CiljnaVrednost { get; set; }

        public decimal? OstvarenaVrednost { get; set; }

        public string? JedinicaMere { get; set; }
    }

    public class IndikatorProjektaUpsertDto
    {
        public int IdProjekta { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public decimal? CiljnaVrednost { get; set; }

        public decimal? OstvarenaVrednost { get; set; }

        public string? JedinicaMere { get; set; }
    }
}