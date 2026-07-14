namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class DoktorandDto
    {
        public int IdOsobe { get; set; }

        public string? ImePrezime { get; set; }

        public string? StudijskiProgram { get; set; }

        public string? TemaRada { get; set; }

        public int? IdMentora { get; set; }

        public string? ImePrezimeMentora { get; set; }
    }

    public class DoktorandUpsertDto
    {
        public int IdOsobe { get; set; }

        public string? StudijskiProgram { get; set; }

        public string? TemaRada { get; set; }

        public int? IdMentora { get; set; }
    }
}