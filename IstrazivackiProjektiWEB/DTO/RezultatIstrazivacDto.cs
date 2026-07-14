namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class RezultatIstrazivacDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public int IdOsobe { get; set; }

        public string? ImePrezimeIstrazivaca { get; set; }

        public string UlogaNaRezultatu { get; set; } = string.Empty;
    }

    public class RezultatIstrazivacUpsertDto
    {
        public int IdRezultata { get; set; }

        public int IdOsobe { get; set; }

        public string UlogaNaRezultatu { get; set; } = string.Empty;
    }
}