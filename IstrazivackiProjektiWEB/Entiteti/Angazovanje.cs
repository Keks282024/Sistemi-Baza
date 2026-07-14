using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Angazovanje
    {
        public virtual int IdAngazovanja { get; set; }

        public virtual Osoba Osoba { get; set; } = null!;
        public virtual Projekat Projekat { get; set; } = null!;

        public virtual DateTime DatumOd { get; set; }
        public virtual DateTime? DatumDo { get; set; }

        public virtual string UlogaNaProjektu { get; set; } = string.Empty;
        public virtual decimal ProcenatAngazovanja { get; set; }

        public virtual FinansijskiIzvor? FinansijskiIzvor { get; set; }
    }
}
