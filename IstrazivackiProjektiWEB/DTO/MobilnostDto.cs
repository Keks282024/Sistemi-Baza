namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class MobilnostDto
    {
        public int IdMobilnosti { get; set; }

        public int IdOsobe { get; set; }
        public string? ImePrezimeOsobe { get; set; }

        public int IdProjekta { get; set; }
        public string? NazivProjekta { get; set; }

        public int? IdPolazneInstitucije { get; set; }
        public string? NazivPolazneInstitucije { get; set; }

        public int? IdOdredisneInstitucije { get; set; }
        public string? NazivOdredisneInstitucije { get; set; }

        public string? CiljMobilnosti { get; set; }

        public DateTime DatumOd { get; set; }

        public DateTime DatumDo { get; set; }

        public decimal? Troskovi { get; set; }
    }

    public class MobilnostUpsertDto
    {
        public int IdOsobe { get; set; }

        public int IdProjekta { get; set; }

        public int? IdPolazneInstitucije { get; set; }

        public int? IdOdredisneInstitucije { get; set; }

        public string? CiljMobilnosti { get; set; }

        public DateTime DatumOd { get; set; }

        public DateTime DatumDo { get; set; }

        public decimal? Troskovi { get; set; }
    }
}