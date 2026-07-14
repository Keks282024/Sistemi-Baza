using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class ObukaRadionica
    {
        public virtual int IdObuke { get; set; }

        public virtual Projekat Projekat { get; set; } = null!;

        public virtual string Tema { get; set; } = string.Empty;

        public virtual DateTime DatumOd { get; set; }

        public virtual DateTime DatumDo { get; set; }

        public virtual string? Materijali { get; set; }

        public virtual string? Evaluacija { get; set; }

        public virtual IList<UcesceNaObuci> Ucesnici { get; set; } = new List<UcesceNaObuci>();
    }
}