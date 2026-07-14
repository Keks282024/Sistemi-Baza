namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class DiseminacionaAktivnostDto
    {
        public int IdAktivnosti { get; set; }

        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public string VrstaAktivnosti { get; set; } = string.Empty;

        public string? CiljnaGrupa { get; set; }

        public string? KanalKomunikacije { get; set; }

        public DateTime Datum { get; set; }

        public int? IdOdgovorneOsobe { get; set; }

        public string? ImePrezimeOdgovorneOsobe { get; set; }

        public int? BrojUcesnika { get; set; }

        public int? BrojPregleda { get; set; }

        public int? BrojObjavaUMedijima { get; set; }

        public string? OpisPokazatelja { get; set; }
    }

    public class DiseminacionaAktivnostUpsertDto
    {
        public int IdProjekta { get; set; }

        public string VrstaAktivnosti { get; set; } = string.Empty;

        public string? CiljnaGrupa { get; set; }

        public string? KanalKomunikacije { get; set; }

        public DateTime Datum { get; set; }

        public int? IdOdgovorneOsobe { get; set; }

        public int? BrojUcesnika { get; set; }

        public int? BrojPregleda { get; set; }

        public int? BrojObjavaUMedijima { get; set; }

        public string? OpisPokazatelja { get; set; }
    }
}