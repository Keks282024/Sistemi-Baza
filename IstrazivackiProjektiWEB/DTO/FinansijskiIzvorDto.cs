namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class FinansijskiIzvorDto
    {
        public int IdFinansijskogIzvora { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string TipIzvora { get; set; } = string.Empty;

        public string? Opis { get; set; }
    }

    public class FinansijskiIzvorUpsertDto
    {
        public string Naziv { get; set; } = string.Empty;

        public string TipIzvora { get; set; } = string.Empty;

        public string? Opis { get; set; }
    }
}