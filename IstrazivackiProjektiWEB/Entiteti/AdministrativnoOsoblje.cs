using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class AdministrativnoOsoblje
    {
        public virtual int IdOsobe { get; set; }

        public virtual string? Pozicija { get; set; }
    }
}