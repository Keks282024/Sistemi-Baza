using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Softver
    {
        public virtual int IdRezultata { get; set; }

        public virtual string? Verzija { get; set; }
        public virtual string? RepozitorijumUrl { get; set; }
        public virtual string? Licenca { get; set; }
        public virtual string? Tehnologija { get; set; }
    }
}