namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class PartnerUKonzorcijumuDto
    {
        public int IdUgovora { get; set; }

        public string? BrojUgovora { get; set; }

        public int IdPartnera { get; set; }

        public string? NazivPartnera { get; set; }

        public string? UlogaUKonzorcijumu { get; set; }
    }

    public class PartnerUKonzorcijumuUpsertDto
    {
        public int IdUgovora { get; set; }

        public int IdPartnera { get; set; }

        public string? UlogaUKonzorcijumu { get; set; }
    }
}