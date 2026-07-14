using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class UcescePartneraNaProjektu
    {
        public virtual Projekat Projekat { get; set; } = null!;

        public virtual Partner Partner { get; set; } = null!;

        public virtual string? UlogaNaProjektu { get; set; }

        public virtual DateTime? DatumOd { get; set; }

        public virtual DateTime? DatumDo { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is not UcescePartneraNaProjektu other)
                return false;

            return Projekat?.IdProjekta == other.Projekat?.IdProjekta
                && Partner?.IdPartnera == other.Partner?.IdPartnera;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                Projekat?.IdProjekta,
                Partner?.IdPartnera
            );
        }
    }
}