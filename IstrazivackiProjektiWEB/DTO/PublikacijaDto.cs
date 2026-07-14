namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class PublikacijaDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public string? Doi { get; set; }

        public string? NazivIzvora { get; set; }

        public int? GodinaObjave { get; set; }

        public string? IsbnIssn { get; set; }
    }

    public class PublikacijaUpsertDto
    {
        public int IdRezultata { get; set; }

        public string? Doi { get; set; }

        public string? NazivIzvora { get; set; }

        public int? GodinaObjave { get; set; }

        public string? IsbnIssn { get; set; }
    }
}