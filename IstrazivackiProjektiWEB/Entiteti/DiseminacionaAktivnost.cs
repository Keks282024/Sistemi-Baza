using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IstrazivackiProjekti.Entiteti
{
    public class DiseminacionaAktivnost
    {
        public virtual int IdAktivnosti { get; set; }

        public virtual Projekat Projekat { get; set; } = null!;

        public virtual string VrstaAktivnosti { get; set; } = string.Empty;

        public virtual string? CiljnaGrupa { get; set; }

        public virtual string? KanalKomunikacije { get; set; }

        public virtual DateTime Datum { get; set; }

        public virtual Osoba? OdgovornaOsoba { get; set; }

        public virtual int? BrojUcesnika { get; set; }

        public virtual int? BrojPregleda { get; set; }

        public virtual int? BrojObjavaUMedijima { get; set; }

        public virtual string? OpisPokazatelja { get; set; }
    }
}