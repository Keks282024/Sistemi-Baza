using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class KontaktOsobaPartnera
    {
        public virtual int IdKontaktOsobe { get; set; }

        public virtual Partner Partner { get; set; } = null!;

        public virtual string Ime { get; set; } = string.Empty;

        public virtual string Prezime { get; set; } = string.Empty;

        public virtual string? Email { get; set; }

        public virtual string? Telefon { get; set; }

        public virtual string? Pozicija { get; set; }
    }
}