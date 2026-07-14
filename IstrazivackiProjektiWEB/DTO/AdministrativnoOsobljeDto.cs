namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class AdministrativnoOsobljeDto
    {
        public int IdOsobe { get; set; }

        public string? ImePrezime { get; set; }

        public string Pozicija { get; set; } = string.Empty;
    }

    public class AdministrativnoOsobljeUpsertDto
    {
        public int IdOsobe { get; set; }

        public string Pozicija { get; set; } = string.Empty;
    }
}