using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Sastanak
    {
        public virtual int IdSastanka { get; set; }

        public virtual Projekat Projekat { get; set; } = null!;

        public virtual DateTime Datum { get; set; }

        public virtual string? Lokacija { get; set; }

        public virtual string? Agenda { get; set; }

        public virtual string? Zapisnik { get; set; }

        public virtual string? Odluke { get; set; }

        public virtual IList<UcesnikSastanka> Ucesnici { get; set; } = new List<UcesnikSastanka>();
    }
}