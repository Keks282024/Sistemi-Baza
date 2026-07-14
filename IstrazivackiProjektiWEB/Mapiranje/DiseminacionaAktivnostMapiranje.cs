using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class DiseminacionaAktivnostMapiranje : ClassMap<DiseminacionaAktivnost>
    {
        public DiseminacionaAktivnostMapiranje()
        {
            Table("DISEMINACIONA_AKTIVNOST");

            Id(x => x.IdAktivnosti)
                .Column("ID_AKTIVNOSTI")
                .GeneratedBy.Assigned();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.VrstaAktivnosti)
                .Column("VRSTA_AKTIVNOSTI")
                .Not.Nullable();

            Map(x => x.CiljnaGrupa)
                .Column("CILJNA_GRUPA");

            Map(x => x.KanalKomunikacije)
                .Column("KANAL_KOMUNIKACIJE");

            Map(x => x.Datum)
                .Column("DATUM")
                .Not.Nullable();

            References(x => x.OdgovornaOsoba)
                .Column("ID_ODGOVORNE_OSOBE")
                .Cascade.None();

            Map(x => x.BrojUcesnika)
                .Column("BROJ_UCESNIKA");

            Map(x => x.BrojPregleda)
                .Column("BROJ_PREGLEDA");

            Map(x => x.BrojObjavaUMedijima)
                .Column("BROJ_OBJAVA_U_MEDIJIMA");

            Map(x => x.OpisPokazatelja)
                .Column("OPIS_POKAZATELJA")
                .CustomSqlType("CLOB");
        }
    }
}