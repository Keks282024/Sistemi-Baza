using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class RezultatIstrazivac
    {
        public virtual Rezultat Rezultat { get; set; } = null!;

        public virtual Istrazivac Istrazivac { get; set; } = null!;

        public virtual string? UlogaNaRezultatu { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not RezultatIstrazivac other)
                return false;

            return Rezultat?.IdRezultata == other.Rezultat?.IdRezultata
                && Istrazivac?.IdOsobe == other.Istrazivac?.IdOsobe;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Rezultat?.IdRezultata,
                Istrazivac?.IdOsobe
            );
        }
    }
}