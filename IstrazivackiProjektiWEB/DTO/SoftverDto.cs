namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class SoftverDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public string? Verzija { get; set; }

        public string? RepozitorijumUrl { get; set; }

        public string? Licenca { get; set; }

        public string? Tehnologija { get; set; }
    }

    public class SoftverUpsertDto
    {
        public int IdRezultata { get; set; }

        public string? Verzija { get; set; }

        public string? RepozitorijumUrl { get; set; }

        public string? Licenca { get; set; }

        public string? Tehnologija { get; set; }
    }
}