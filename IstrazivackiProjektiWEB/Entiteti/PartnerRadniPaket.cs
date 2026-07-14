using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class PartnerRadniPaket
    {
        public virtual Partner Partner { get; set; } = null!;

        public virtual RadniPaket RadniPaket { get; set; } = null!;

        public virtual string? Uloga { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not PartnerRadniPaket other)
                return false;

            return Partner?.IdPartnera == other.Partner?.IdPartnera
                && RadniPaket?.IdRadnogPaketa == other.RadniPaket?.IdRadnogPaketa;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Partner?.IdPartnera,
                RadniPaket?.IdRadnogPaketa
            );
        }
    }
}