using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class UcesnikSastanka
    {
        public virtual Sastanak Sastanak { get; set; } = null!;

        public virtual Osoba Osoba { get; set; } = null!;

        public virtual string? UlogaNaSastanku { get; set; }

        public virtual string Prisustvovao { get; set; } = string.Empty;

        public override bool Equals(object? obj)
        {
            if (obj is not UcesnikSastanka other)
                return false;

            return Sastanak?.IdSastanka == other.Sastanak?.IdSastanka
                && Osoba?.IdOsobe == other.Osoba?.IdOsobe;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Sastanak?.IdSastanka,
                Osoba?.IdOsobe
            );
        }
    }
}