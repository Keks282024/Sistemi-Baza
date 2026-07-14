using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class AngazovanjeMapiranje : ClassMap<Angazovanje>
    {
        public AngazovanjeMapiranje()
        {
            Table("ANGAZOVANJE");

            Id(x => x.IdAngazovanja)
                .Column("ID_ANGAZOVANJA")
                .GeneratedBy.Assigned();

            References(x => x.Osoba)
                .Column("ID_OSOBE")
                .Not.Nullable()
                .Cascade.None();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.DatumOd)
                .Column("DATUM_OD")
                .Not.Nullable();

            Map(x => x.DatumDo)
                .Column("DATUM_DO");

            Map(x => x.UlogaNaProjektu)
                .Column("ULOGA_NA_PROJEKTU")
                .Not.Nullable();

            Map(x => x.ProcenatAngazovanja)
                .Column("PROCENAT_ANGAZOVANJA")
                .Not.Nullable();

            References(x => x.FinansijskiIzvor)
                .Column("ID_FINANSIJSKOG_IZVORA")
                .Cascade.None();
        }
    }
}