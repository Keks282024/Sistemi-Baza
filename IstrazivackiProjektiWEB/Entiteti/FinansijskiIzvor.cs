using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class FinansijskiIzvor
    {
        public virtual int IdFinansijskogIzvora { get; set; }

        public virtual string Naziv { get; set; } = string.Empty;
        public virtual string TipIzvora { get; set; } = string.Empty;
        public virtual string? Opis { get; set; }

        public virtual IList<Angazovanje> Angazovanja { get; set; } = new List<Angazovanje>();
    }
}