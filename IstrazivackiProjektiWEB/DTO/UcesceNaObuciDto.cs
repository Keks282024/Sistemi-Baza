namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class UcesceNaObuciDto
    {
        public int IdObuke { get; set; }

        public string? TemaObuke { get; set; }

        public int IdOsobe { get; set; }

        public string? ImePrezimeOsobe { get; set; }

        public string Uloga { get; set; } = string.Empty;
    }

    public class UcesceNaObuciUpsertDto
    {
        public int IdObuke { get; set; }

        public int IdOsobe { get; set; }

        public string Uloga { get; set; } = string.Empty;
    }
}