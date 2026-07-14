using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Dataset
    {
        public virtual int IdRezultata { get; set; }

        public virtual string? Doi { get; set; }
        public virtual string? FormatPodataka { get; set; }
        public virtual string? LokacijaPodataka { get; set; }
        public virtual string? Velicina { get; set; }
        public virtual string? Licenca { get; set; }
    }
}