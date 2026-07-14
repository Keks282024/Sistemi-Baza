namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class IstrazivacDto
    {
        public int IdOsobe { get; set; }

        public string? ImePrezime { get; set; }

        public string? Orcid { get; set; }

        public string? NaucneOblasti { get; set; }

        public string? IskustvoPrethodniProjekti { get; set; }
    }

    public class IstrazivacUpsertDto
    {
        public int IdOsobe { get; set; }

        public string? Orcid { get; set; }

        public string? NaucneOblasti { get; set; }

        public string? IskustvoPrethodniProjekti { get; set; }
    }
}