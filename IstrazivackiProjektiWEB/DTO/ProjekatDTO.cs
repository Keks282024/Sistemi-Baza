namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class ProjekatDto
    {
        public int IdProjekta { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string? Akronim { get; set; }
        public string? Opis { get; set; }
        public string? OblastIstrazivanja { get; set; }
        public string? ProgramFinansiranja { get; set; }
        public DateTime DatumPocetka { get; set; }
        public DateTime? DatumZavrsetka { get; set; }
        public decimal? UkupanBudzet { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TipProjekta { get; set; } = string.Empty;
    }

    public class ProjekatUpsertDto
    {
        public string Naziv { get; set; } = string.Empty;
        public string? Akronim { get; set; }
        public string? Opis { get; set; }
        public string? OblastIstrazivanja { get; set; }
        public string? ProgramFinansiranja { get; set; }
        public DateTime DatumPocetka { get; set; }
        public DateTime? DatumZavrsetka { get; set; }
        public decimal? UkupanBudzet { get; set; }
        public string Status { get; set; } = string.Empty;
        public string TipProjekta { get; set; } = string.Empty;
    }
}