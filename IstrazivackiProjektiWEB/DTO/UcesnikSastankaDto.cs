namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class UcesnikSastankaDto
    {
        public int IdSastanka { get; set; }

        public DateTime DatumSastanka { get; set; }

        public string? LokacijaSastanka { get; set; }

        public int IdOsobe { get; set; }

        public string? ImePrezimeOsobe { get; set; }

        public string UlogaNaSastanku { get; set; } = string.Empty;

        public string Prisustvovao { get; set; } = string.Empty;
    }

    public class UcesnikSastankaUpsertDto
    {
        public int IdSastanka { get; set; }

        public int IdOsobe { get; set; }

        public string UlogaNaSastanku { get; set; } = string.Empty;

        public string Prisustvovao { get; set; } = string.Empty;
    }
}