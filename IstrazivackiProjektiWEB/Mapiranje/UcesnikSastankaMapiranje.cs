using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class UcesnikSastankaMapiranje : ClassMap<UcesnikSastanka>
    {
        public UcesnikSastankaMapiranje()
        {
            Table("UCESNIK_SASTANKA");

            CompositeId()
                .KeyReference(x => x.Sastanak, "ID_SASTANKA")
                .KeyReference(x => x.Osoba, "ID_OSOBE");

            Map(x => x.UlogaNaSastanku)
                .Column("ULOGA_NA_SASTANKU");

            Map(x => x.Prisustvovao)
                .Column("PRISUSTVOVAO")
                .Not.Nullable();
        }
    }
}