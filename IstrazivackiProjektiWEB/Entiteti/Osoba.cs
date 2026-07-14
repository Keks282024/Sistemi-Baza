using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Osoba
    {
        public virtual int IdOsobe { get; set; }

        public virtual string Ime { get; set; } = string.Empty;
        public virtual string Prezime { get; set; } = string.Empty;
        public virtual string? Email { get; set; }
        public virtual string? Telefon { get; set; }
        public virtual string? ZvanjeIliUloga { get; set; }
        public virtual string? OblastEkspertize { get; set; }

        public virtual Partner? Afilijacija { get; set; }

        public virtual string StatusAngazovanja { get; set; } = string.Empty;

        public virtual IList<Angazovanje> Angazovanja { get; set; } = new List<Angazovanje>();
    }
}
