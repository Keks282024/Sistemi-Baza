namespace IstrazivackiProjekti.WebAPI.DTOs
{
    public class RezultatZadatakDto
    {
        public int IdRezultata { get; set; }

        public string? NazivRezultata { get; set; }

        public int IdZadatka { get; set; }

        public string? NazivZadatka { get; set; }

        public int? IdRadnogPaketa { get; set; }

        public string? NazivRadnogPaketa { get; set; }
    }

    public class RezultatZadatakUpsertDto
    {
        public int IdRezultata { get; set; }

        public int IdZadatka { get; set; }
    }
}