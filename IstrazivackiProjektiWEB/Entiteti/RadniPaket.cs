using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class RadniPaket
    {
        public virtual int IdRadnogPaketa { get; set; }

        public virtual Projekat Projekat { get; set; } = null!;

        public virtual int RedniBroj { get; set; }
        public virtual string Naziv { get; set; } = string.Empty;
        public virtual string? Opis { get; set; }

        public virtual DateTime? DatumPocetka { get; set; }
        public virtual DateTime? DatumZavrsetka { get; set; }

        public virtual Partner? OdgovornaInstitucija { get; set; }
        public virtual Osoba? OdgovornoLice { get; set; }

        public virtual decimal? Budzet { get; set; }

        public virtual string StatusRealizacije { get; set; } = string.Empty;

        public virtual IList<Zadatak> Zadaci { get; set; } = new List<Zadatak>();
    }
}