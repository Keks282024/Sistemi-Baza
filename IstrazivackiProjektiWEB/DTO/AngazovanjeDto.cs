namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class AngazovanjeDto
    {
        public int IdAngazovanja { get; set; }

        public int IdOsobe { get; set; }
        public string? ImePrezimeOsobe { get; set; }

        public int IdProjekta { get; set; }
        public string? NazivProjekta { get; set; }

        public DateTime DatumOd { get; set; }
        public DateTime? DatumDo { get; set; }

        public string UlogaNaProjektu { get; set; } = string.Empty;

        public decimal ProcenatAngazovanja { get; set; }

        public int? IdFinansijskogIzvora { get; set; }
        public string? NazivFinansijskogIzvora { get; set; }
    }

    public class AngazovanjeUpsertDto
    {
        public int IdOsobe { get; set; }

        public int IdProjekta { get; set; }

        public DateTime DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }

        public string UlogaNaProjektu { get; set; } = string.Empty;

        public decimal ProcenatAngazovanja { get; set; }

        public int? IdFinansijskogIzvora { get; set; }
    }
}