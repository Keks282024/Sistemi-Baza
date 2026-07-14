using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Projekat
    {
        public virtual int IdProjekta { get; set; }

        public virtual string Naziv { get; set; } = string.Empty;
        public virtual string? Akronim { get; set; }
        public virtual string? Opis { get; set; }
        public virtual string? OblastIstrazivanja { get; set; }
        public virtual string? ProgramFinansiranja { get; set; }

        public virtual DateTime DatumPocetka { get; set; }
        public virtual DateTime? DatumZavrsetka { get; set; }

        public virtual decimal? UkupanBudzet { get; set; }

        public virtual string Status { get; set; } = string.Empty;
        public virtual string TipProjekta { get; set; } = string.Empty;

        public virtual IList<RadniPaket> RadniPaketi { get; set; } = new List<RadniPaket>();

        public virtual IList<Angazovanje> Angazovanja { get; set; } = new List<Angazovanje>();

        public virtual IList<Rezultat> Rezultati { get; set; } = new List<Rezultat>();

        public virtual IList<ObukaRadionica> ObukeRadionice { get; set; } = new List<ObukaRadionica>();

        public virtual IList<DiseminacionaAktivnost> DiseminacioneAktivnosti { get; set; } = new List<DiseminacionaAktivnost>();
    }
}