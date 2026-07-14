namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class KontaktOsobaPartneraDto
    {
        public int IdKontaktOsobe { get; set; }

        public int IdPartnera { get; set; }

        public string? NazivPartnera { get; set; }

        public string Ime { get; set; } = string.Empty;

        public string Prezime { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Telefon { get; set; }

        public string? Pozicija { get; set; }
    }

    public class KontaktOsobaPartneraUpsertDto
    {
        public int IdPartnera { get; set; }

        public string Ime { get; set; } = string.Empty;

        public string Prezime { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Telefon { get; set; }

        public string? Pozicija { get; set; }
    }
}