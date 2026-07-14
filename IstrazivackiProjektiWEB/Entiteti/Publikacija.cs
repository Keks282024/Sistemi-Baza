using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Publikacija
    {
        public virtual int IdRezultata { get; set; }

        public virtual string? Doi { get; set; }
        public virtual string? NazivIzvora { get; set; }
        public virtual int? GodinaObjave { get; set; }
        public virtual string? IsbnIssn { get; set; }
    }
}