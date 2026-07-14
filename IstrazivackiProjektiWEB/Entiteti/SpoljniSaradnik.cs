using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class SpoljniSaradnik
    {
        public virtual int IdOsobe { get; set; }

        public virtual string? TipSaradnje { get; set; }
    }
}