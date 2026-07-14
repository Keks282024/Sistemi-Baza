using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Patent
    {
        public virtual int IdRezultata { get; set; }

        public virtual string? BrojPatenta { get; set; }

        public virtual DateTime? DatumPrijave { get; set; }

        public virtual DateTime? DatumOdobrenja { get; set; }

        public virtual string? StatusPatenta { get; set; }
    }
}