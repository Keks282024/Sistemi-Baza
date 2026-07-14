using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class Rezultat
    {
        public virtual int IdRezultata { get; set; }

        public virtual Projekat Projekat { get; set; } = null!;

        public virtual string Naziv { get; set; } = string.Empty;
        public virtual string TipRezultata { get; set; } = string.Empty;
        public virtual string? Opis { get; set; }

        public virtual string Status { get; set; } = string.Empty;

        public virtual DateTime? PlaniraniDatumRealizacije { get; set; }
        public virtual DateTime? StvarniDatumRealizacije { get; set; }

        public virtual Osoba? OdgovornaOsoba { get; set; }
        public virtual Partner? OdgovorniPartner { get; set; }

        public virtual string NivoVidljivosti { get; set; } = string.Empty;
        public virtual string? NacinDiseminacije { get; set; }
        public virtual string? OgranicenjaPristupa { get; set; }

        public virtual IList<Zadatak> Zadaci { get; set; } = new List<Zadatak>();
    }
}