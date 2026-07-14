namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class KonzorcioniUgovorDto
    {
        public int IdUgovora { get; set; }

        public string BrojUgovora { get; set; } = string.Empty;

        public DateTime? DatumPotpisivanja { get; set; }

        public DateTime? DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }

        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }
    }

    public class KonzorcioniUgovorUpsertDto
    {
        public string BrojUgovora { get; set; } = string.Empty;

        public DateTime? DatumPotpisivanja { get; set; }

        public DateTime? DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }

        public int IdProjekta { get; set; }
    }
}