namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class PartnerRadniPaketDto
    {
        public int IdPartnera { get; set; }

        public string? NazivPartnera { get; set; }

        public int IdRadnogPaketa { get; set; }

        public string? NazivRadnogPaketa { get; set; }

        public int? IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public string Uloga { get; set; } = string.Empty;
    }

    public class PartnerRadniPaketUpsertDto
    {
        public int IdPartnera { get; set; }

        public int IdRadnogPaketa { get; set; }

        public string Uloga { get; set; } = string.Empty;
    }
}