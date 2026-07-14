using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class SastanakMapiranje : ClassMap<Sastanak>
    {
        public SastanakMapiranje()
        {
            Table("SASTANAK");

            Id(x => x.IdSastanka)
                .Column("ID_SASTANKA")
                .GeneratedBy.Assigned();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.Datum)
                .Column("DATUM")
                .Not.Nullable();

            Map(x => x.Lokacija)
                .Column("LOKACIJA");

            Map(x => x.Agenda)
                .Column("AGENDA")
                .CustomSqlType("CLOB");

            Map(x => x.Zapisnik)
                .Column("ZAPISNIK")
                .CustomSqlType("CLOB");

            Map(x => x.Odluke)
                .Column("ODLUKE")
                .CustomSqlType("CLOB");

            HasMany(x => x.Ucesnici)
                .KeyColumn("ID_SASTANKA")
                .Inverse()
                .Cascade.None();
        }
    }
}