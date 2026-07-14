using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Mobilnost
    {
        public virtual int IdMobilnosti { get; set; }

        public virtual Osoba Osoba { get; set; } = null!;
        public virtual Projekat Projekat { get; set; } = null!;

        public virtual Partner? PolaznaInstitucija { get; set; }
        public virtual Partner? OdredisnaInstitucija { get; set; }

        public virtual string? CiljMobilnosti { get; set; }

        public virtual DateTime DatumOd { get; set; }
        public virtual DateTime DatumDo { get; set; }

        public virtual decimal? Troskovi { get; set; }
    }
}