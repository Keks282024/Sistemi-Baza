namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class ZadatakDto
    {
        public int IdZadatka { get; set; }

        public int IdRadnogPaketa { get; set; }
        public string? NazivRadnogPaketa { get; set; }

        public int? IdProjekta { get; set; }
        public string? NazivProjekta { get; set; }

        public int RedniBroj { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public DateTime? DatumPocetka { get; set; }

        public DateTime? DatumZavrsetka { get; set; }

        public string Status { get; set; } = string.Empty;
    }

    public class ZadatakUpsertDto
    {
        public int IdRadnogPaketa { get; set; }

        public int RedniBroj { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public DateTime? DatumPocetka { get; set; }

        public DateTime? DatumZavrsetka { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}