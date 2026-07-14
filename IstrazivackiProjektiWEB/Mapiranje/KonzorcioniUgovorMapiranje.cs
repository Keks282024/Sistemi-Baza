using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class KonzorcioniUgovorMapiranje : ClassMap<KonzorcioniUgovor>
    {
        public KonzorcioniUgovorMapiranje()
        {
            Table("KONZORCIONI_UGOVOR");

            Id(x => x.IdUgovora)
                .Column("ID_UGOVORA")
                .GeneratedBy.Assigned();

            Map(x => x.BrojUgovora)
                .Column("BROJ_UGOVORA")
                .Not.Nullable();

            Map(x => x.DatumPotpisivanja)
                .Column("DATUM_POTPISIVANJA");

            Map(x => x.DatumOd)
                .Column("DATUM_OD");

            Map(x => x.DatumDo)
                .Column("DATUM_DO");

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();
        }
    }
}