using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class RezultatMapiranje : ClassMap<Rezultat>
    {
        public RezultatMapiranje()
        {
            Table("REZULTAT");

            Id(x => x.IdRezultata)
                .Column("ID_REZULTATA")
                .GeneratedBy.Assigned();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.Naziv)
                .Column("NAZIV")
                .Not.Nullable();

            Map(x => x.TipRezultata)
                .Column("TIP_REZULTATA")
                .Not.Nullable();

            Map(x => x.Opis)
                .Column("OPIS")
                .CustomSqlType("CLOB");

            Map(x => x.Status)
                .Column("STATUS")
                .Not.Nullable();

            Map(x => x.PlaniraniDatumRealizacije)
                .Column("PLANIRANI_DATUM_REALIZACIJE");

            Map(x => x.StvarniDatumRealizacije)
                .Column("STVARNI_DATUM_REALIZACIJE");

            References(x => x.OdgovornaOsoba)
                .Column("ID_ODGOVORNE_OSOBE")
                .Cascade.None();

            References(x => x.OdgovorniPartner)
                .Column("ID_ODGOVORNOG_PARTNERA")
                .Cascade.None();

            Map(x => x.NivoVidljivosti)
                .Column("NIVO_VIDLJIVOSTI")
                .Not.Nullable();

            Map(x => x.NacinDiseminacije)
                .Column("NACIN_DISEMINACIJE");

            Map(x => x.OgranicenjaPristupa)
                .Column("OGRANICENJA_PRISTUPA")
                .CustomSqlType("CLOB");

            HasManyToMany(x => x.Zadaci)
                .Table("REZULTAT_ZADATAK")
                .ParentKeyColumn("ID_REZULTATA")
                .ChildKeyColumn("ID_ZADATKA")
                .Cascade.None();
        }
    }
}