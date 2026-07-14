namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class RezultatDto
    {
        public int IdRezultata { get; set; }

        public int IdProjekta { get; set; }
        public string? NazivProjekta { get; set; }

        public string Naziv { get; set; } = string.Empty;
        public string TipRezultata { get; set; } = string.Empty;
        public string? Opis { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? PlaniraniDatumRealizacije { get; set; }
        public DateTime? StvarniDatumRealizacije { get; set; }

        public int? IdOdgovorneOsobe { get; set; }
        public string? ImePrezimeOdgovorneOsobe { get; set; }

        public int? IdOdgovornogPartnera { get; set; }
        public string? NazivOdgovornogPartnera { get; set; }

        public string NivoVidljivosti { get; set; } = string.Empty;
        public string? NacinDiseminacije { get; set; }
        public string? OgranicenjaPristupa { get; set; }
    }

    public class RezultatUpsertDto
    {
        public int IdProjekta { get; set; }

        public string Naziv { get; set; } = string.Empty;
        public string TipRezultata { get; set; } = string.Empty;
        public string? Opis { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime? PlaniraniDatumRealizacije { get; set; }
        public DateTime? StvarniDatumRealizacije { get; set; }

        public int? IdOdgovorneOsobe { get; set; }

        public int? IdOdgovornogPartnera { get; set; }

        public string NivoVidljivosti { get; set; } = string.Empty;
        public string? NacinDiseminacije { get; set; }
        public string? OgranicenjaPristupa { get; set; }
    }
}