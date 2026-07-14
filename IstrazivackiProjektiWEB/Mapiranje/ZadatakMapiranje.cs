using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class ZadatakMapiranje : ClassMap<Zadatak>
    {
        public ZadatakMapiranje()
        {
            Table("ZADATAK");

            Id(x => x.IdZadatka)
                .Column("ID_ZADATKA")
                .GeneratedBy.Assigned();

            References(x => x.RadniPaket)
                .Column("ID_RADNOG_PAKETA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.RedniBroj)
                .Column("REDNI_BROJ")
                .Not.Nullable();

            Map(x => x.Naziv)
                .Column("NAZIV")
                .Not.Nullable();

            Map(x => x.Opis)
                .Column("OPIS")
                .CustomSqlType("CLOB");

            Map(x => x.DatumPocetka)
                .Column("DATUM_POCETKA");

            Map(x => x.DatumZavrsetka)
                .Column("DATUM_ZAVRSETKA");

            Map(x => x.Status)
                .Column("STATUS")
                .Not.Nullable();
        }
    }
}