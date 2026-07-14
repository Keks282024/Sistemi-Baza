using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Zadatak
    {
        public virtual int IdZadatka { get; set; }

        public virtual RadniPaket RadniPaket { get; set; } = null!;

        public virtual int RedniBroj { get; set; }

        public virtual string Naziv { get; set; } = string.Empty;

        public virtual string? Opis { get; set; }

        public virtual DateTime? DatumPocetka { get; set; }

        public virtual DateTime? DatumZavrsetka { get; set; }

        public virtual string Status { get; set; } = string.Empty;
    }
}
