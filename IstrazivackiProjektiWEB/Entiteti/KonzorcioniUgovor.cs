using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class KonzorcioniUgovor
    {
        public virtual int IdUgovora { get; set; }

        public virtual string BrojUgovora { get; set; } = string.Empty;

        public virtual DateTime? DatumPotpisivanja { get; set; }

        public virtual DateTime? DatumOd { get; set; }

        public virtual DateTime? DatumDo { get; set; }

        public virtual Projekat Projekat { get; set; } = null!;
    }
}