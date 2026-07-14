using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Partner
    {
        public virtual int IdPartnera { get; protected set; }

        public virtual string Naziv { get; set; } = string.Empty;
        public virtual string? Drzava { get; set; }
        public virtual string? Grad { get; set; }
        public virtual string TipOrganizacije { get; set; } = string.Empty;
        public virtual string? Adresa { get; set; }
        public virtual string? Telefon { get; set; }
        public virtual string? Email { get; set; }

        public virtual IList<KontaktOsobaPartnera> KontaktOsobe { get; set; } = new List<KontaktOsobaPartnera>();
    }
}
