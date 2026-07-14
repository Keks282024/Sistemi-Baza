namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class SastanakDto
    {
        public int IdSastanka { get; set; }

        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public DateTime Datum { get; set; }

        public string? Lokacija { get; set; }

        public string? Agenda { get; set; }

        public string? Zapisnik { get; set; }

        public string? Odluke { get; set; }
    }

    public class SastanakUpsertDto
    {
        public int IdProjekta { get; set; }

        public DateTime Datum { get; set; }

        public string? Lokacija { get; set; }

        public string? Agenda { get; set; }

        public string? Zapisnik { get; set; }

        public string? Odluke { get; set; }
    }
}