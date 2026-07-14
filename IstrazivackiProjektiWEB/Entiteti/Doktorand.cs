using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Doktorand
    {
        public virtual int IdOsobe { get; set; }

        public virtual string? StudijskiProgram { get; set; }

        public virtual string? TemaRada { get; set; }

        public virtual Istrazivac? Mentor { get; set; }
    }
}