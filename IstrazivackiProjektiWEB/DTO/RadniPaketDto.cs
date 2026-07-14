namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class RadniPaketDto
    {
        public int IdRadnogPaketa { get; set; }

        public int IdProjekta { get; set; }
        public string? NazivProjekta { get; set; }

        public int RedniBroj { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string? Opis { get; set; }

        public DateTime? DatumPocetka { get; set; }
        public DateTime? DatumZavrsetka { get; set; }

        public int? IdOdgovorneInstitucije { get; set; }
        public string? NazivOdgovorneInstitucije { get; set; }

        public int? IdOdgovornogLica { get; set; }
        public string? ImePrezimeOdgovornogLica { get; set; }

        public decimal? Budzet { get; set; }

        public string StatusRealizacije { get; set; } = string.Empty;
    }

    public class RadniPaketUpsertDto
    {
        public int IdProjekta { get; set; }

        public int RedniBroj { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string? Opis { get; set; }

        public DateTime? DatumPocetka { get; set; }

        public DateTime? DatumZavrsetka { get; set; }

        public int? IdOdgovorneInstitucije { get; set; }

        public int? IdOdgovornogLica { get; set; }

        public decimal? Budzet { get; set; }

        public string StatusRealizacije { get; set; } = string.Empty;
    }
}