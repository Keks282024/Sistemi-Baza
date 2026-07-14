using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class RezultatPartner
    {
        public virtual Rezultat Rezultat { get; set; } = null!;

        public virtual Partner Partner { get; set; } = null!;

        public virtual string? Uloga { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not RezultatPartner other)
                return false;

            return Rezultat?.IdRezultata == other.Rezultat?.IdRezultata
                && Partner?.IdPartnera == other.Partner?.IdPartnera;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Rezultat?.IdRezultata,
                Partner?.IdPartnera
            );
        }
    }
}