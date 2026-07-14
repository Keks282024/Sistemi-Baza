using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class MobilnostMapiranje : ClassMap<Mobilnost>
    {
        public MobilnostMapiranje()
        {
            Table("MOBILNOST");

            Id(x => x.IdMobilnosti)
                .Column("ID_MOBILNOSTI")
                .GeneratedBy.Assigned();

            References(x => x.Osoba)
                .Column("ID_OSOBE")
                .Not.Nullable()
                .Cascade.None();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            References(x => x.PolaznaInstitucija)
                .Column("ID_POLAZNE_INSTITUCIJE")
                .Cascade.None();

            References(x => x.OdredisnaInstitucija)
                .Column("ID_ODREDISNE_INSTITUCIJE")
                .Cascade.None();

            Map(x => x.CiljMobilnosti)
                .Column("CILJ_MOBILNOSTI")
                .CustomSqlType("CLOB");

            Map(x => x.DatumOd)
                .Column("DATUM_OD")
                .Not.Nullable();

            Map(x => x.DatumDo)
                .Column("DATUM_DO")
                .Not.Nullable();

            Map(x => x.Troskovi)
                .Column("TROSKOVI");
        }
    }
}