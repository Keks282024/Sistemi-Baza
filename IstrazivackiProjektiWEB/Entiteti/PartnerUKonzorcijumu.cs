using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class PartnerUKonzorcijumu
    {
        public virtual KonzorcioniUgovor KonzorcioniUgovor { get; set; } = null!;

        public virtual Partner Partner { get; set; } = null!;

        public virtual string? UlogaUKonzorcijumu { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not PartnerUKonzorcijumu other)
                return false;

            return KonzorcioniUgovor?.IdUgovora == other.KonzorcioniUgovor?.IdUgovora
                && Partner?.IdPartnera == other.Partner?.IdPartnera;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                KonzorcioniUgovor?.IdUgovora,
                Partner?.IdPartnera
            );
        }
    }
}