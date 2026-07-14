using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class IndikatorProjekta
    {
        public virtual int IdIndikatora { get; set; }

        public virtual MedjunarodniProjekat MedjunarodniProjekat { get; set; } = null!;

        public virtual string Naziv { get; set; } = string.Empty;

        public virtual string? Opis { get; set; }

        public virtual decimal? CiljnaVrednost { get; set; }

        public virtual decimal? OstvarenaVrednost { get; set; }

        public virtual string? JedinicaMere { get; set; }
    }
}