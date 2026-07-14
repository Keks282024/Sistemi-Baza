namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class RezultatFinansiranjeDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public int IdFinansijskogIzvora { get; set; }

        public string? NazivFinansijskogIzvora { get; set; }

        public decimal? Iznos { get; set; }

        public string? Napomena { get; set; }
    }

    public class RezultatFinansiranjeUpsertDto
    {
        public int IdRezultata { get; set; }

        public int IdFinansijskogIzvora { get; set; }

        public decimal? Iznos { get; set; }

        public string? Napomena { get; set; }
    }
}