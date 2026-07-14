using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class RadniPaketMapiranje : ClassMap<RadniPaket>
    {
        public RadniPaketMapiranje()
        {
            Table("RADNI_PAKET");

            Id(x => x.IdRadnogPaketa)
                .Column("ID_RADNOG_PAKETA")
                .GeneratedBy.Assigned();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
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

            References(x => x.OdgovornaInstitucija)
                .Column("ID_ODGOVORNE_INSTITUCIJE")
                .Cascade.None();

            References(x => x.OdgovornoLice)
                .Column("ID_ODGOVORNOG_LICA")
                .Cascade.None();

            Map(x => x.Budzet)
                .Column("BUDZET");

            Map(x => x.StatusRealizacije)
                .Column("STATUS_REALIZACIJE")
                .Not.Nullable();

            HasMany(x => x.Zadaci)
                .KeyColumn("ID_RADNOG_PAKETA")
                .Inverse()
                .Cascade.None();
        }
    }
}