using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class RezultatFinansiranje
    {
        public virtual Rezultat Rezultat { get; set; } = null!;

        public virtual FinansijskiIzvor FinansijskiIzvor { get; set; } = null!;

        public virtual decimal? Iznos { get; set; }

        public virtual string? Napomena { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not RezultatFinansiranje other)
                return false;

            return Rezultat?.IdRezultata == other.Rezultat?.IdRezultata
                && FinansijskiIzvor?.IdFinansijskogIzvora == other.FinansijskiIzvor?.IdFinansijskogIzvora;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Rezultat?.IdRezultata,
                FinansijskiIzvor?.IdFinansijskogIzvora
            );
        }
    }
}