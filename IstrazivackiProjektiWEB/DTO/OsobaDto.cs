namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class OsobaDto
    {
        public int IdOsobe { get; set; }

        public string Ime { get; set; } = string.Empty;

        public string Prezime { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Telefon { get; set; }

        public string? ZvanjeIliUloga { get; set; }

        public string? OblastEkspertize { get; set; }

        public int? IdAfilijacije { get; set; }

        public string? NazivAfilijacije { get; set; }

        public string StatusAngazovanja { get; set; } = string.Empty;
    }

    public class OsobaUpsertDto
    {
        public string Ime { get; set; } = string.Empty;

        public string Prezime { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Telefon { get; set; }

        public string? ZvanjeIliUloga { get; set; }

        public string? OblastEkspertize { get; set; }

        public int? IdAfilijacije { get; set; }

        public string StatusAngazovanja { get; set; } = string.Empty;
    }
}