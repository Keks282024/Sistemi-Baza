namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class PatentDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public string? BrojPatenta { get; set; }

        public DateTime? DatumPrijave { get; set; }

        public DateTime? DatumOdobrenja { get; set; }

        public string? StatusPatenta { get; set; }
    }

    public class PatentUpsertDto
    {
        public int IdRezultata { get; set; }

        public string? BrojPatenta { get; set; }

        public DateTime? DatumPrijave { get; set; }

        public DateTime? DatumOdobrenja { get; set; }

        public string? StatusPatenta { get; set; }
    }
}