namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class MedjunarodniProjekatDto
    {
        public int IdProjekta { get; set; }

        public string? NazivProjekta { get; set; }

        public string? Poziv { get; set; }

        public string? GrantAgreementBroj { get; set; }

        public int? IdKoordinatorskeInstitucije { get; set; }

        public string? NazivKoordinatorskeInstitucije { get; set; }
    }

    public class MedjunarodniProjekatUpsertDto
    {
        public int IdProjekta { get; set; }

        public string? Poziv { get; set; }

        public string? GrantAgreementBroj { get; set; }

        public int? IdKoordinatorskeInstitucije { get; set; }
    }
}