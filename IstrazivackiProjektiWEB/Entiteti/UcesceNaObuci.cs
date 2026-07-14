using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class UcesceNaObuci
    {
        public virtual ObukaRadionica Obuka { get; set; } = null!;

        public virtual Osoba Osoba { get; set; } = null!;

        public virtual string Uloga { get; set; } = string.Empty;

        public override bool Equals(object? obj)
        {
            if (obj is not UcesceNaObuci other)
                return false;

            return Obuka?.IdObuke == other.Obuka?.IdObuke
                && Osoba?.IdOsobe == other.Osoba?.IdOsobe
                && Uloga == other.Uloga;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Obuka?.IdObuke,
                Osoba?.IdOsobe,
                Uloga
            );
        }
    }
}