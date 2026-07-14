using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class RezultatIstrazivacMapiranje : ClassMap<RezultatIstrazivac>
    {
        public RezultatIstrazivacMapiranje()
        {
            Table("REZULTAT_ISTRAZIVAC");

            CompositeId()
                .KeyReference(x => x.Rezultat, "ID_REZULTATA")
                .KeyReference(x => x.Istrazivac, "ID_OSOBE");

            Map(x => x.UlogaNaRezultatu)
                .Column("ULOGA_NA_REZULTATU");
        }
    }
}