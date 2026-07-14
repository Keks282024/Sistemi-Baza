namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class DatasetDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public string? Doi { get; set; }

        public string? FormatPodataka { get; set; }

        public string? LokacijaPodataka { get; set; }

        public string? Velicina { get; set; }

        public string? Licenca { get; set; }
    }

    public class DatasetUpsertDto
    {
        public int IdRezultata { get; set; }

        public string? Doi { get; set; }

        public string? FormatPodataka { get; set; }

        public string? LokacijaPodataka { get; set; }

        public string? Velicina { get; set; }

        public string? Licenca { get; set; }
    }
}