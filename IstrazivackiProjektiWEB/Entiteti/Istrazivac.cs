using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Istrazivac
    {
        public virtual int IdOsobe { get; set; }

        public virtual string? Orcid { get; set; }

        public virtual string? NaucneOblasti { get; set; }

        public virtual string? IskustvoPrethodniProjekti { get; set; }
    }
}