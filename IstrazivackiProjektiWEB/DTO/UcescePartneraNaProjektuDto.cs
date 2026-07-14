namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class UcescePartneraNaProjektuDto
    {
        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public int IdPartnera { get; set; }

        public string? NazivPartnera { get; set; }

        public string UlogaNaProjektu { get; set; } = string.Empty;

        public DateTime? DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }
    }

    public class UcescePartneraNaProjektuUpsertDto
    {
        public int IdProjekta { get; set; }

        public int IdPartnera { get; set; }

        public string UlogaNaProjektu { get; set; } = string.Empty;

        public DateTime? DatumOd { get; set; }

        public DateTime? DatumDo { get; set; }
    }
}