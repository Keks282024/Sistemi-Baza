namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class RezultatPartnerDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public int IdPartnera { get; set; }

        public string? NazivPartnera { get; set; }

        public string Uloga { get; set; } = string.Empty;
    }

    public class RezultatPartnerUpsertDto
    {
        public int IdRezultata { get; set; }

        public int IdPartnera { get; set; }

        public string Uloga { get; set; } = string.Empty;
    }
}