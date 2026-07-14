namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class SpoljniSaradnikDto
    {
        public int IdOsobe { get; set; }

        public string? ImePrezime { get; set; }

        public string TipSaradnje { get; set; } = string.Empty;
    }

    public class SpoljniSaradnikUpsertDto
    {
        public int IdOsobe { get; set; }

        public string TipSaradnje { get; set; } = string.Empty;
    }
}