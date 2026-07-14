using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class ProjekatMapiranje : ClassMap<Projekat>
    {
        public ProjekatMapiranje()
        {
            Table("PROJEKAT");

            Id(x => x.IdProjekta)
                .Column("ID_PROJEKTA")
                .GeneratedBy.Assigned();

            Map(x => x.Naziv)
                .Column("NAZIV")
                .Not.Nullable();

            Map(x => x.Akronim)
                .Column("AKRONIM");

            Map(x => x.Opis)
                .Column("OPIS")
                .CustomSqlType("CLOB");

            Map(x => x.OblastIstrazivanja)
                .Column("OBLAST_ISTRAZIVANJA");

            Map(x => x.ProgramFinansiranja)
                .Column("PROGRAM_FINANSIRANJA");

            Map(x => x.DatumPocetka)
                .Column("DATUM_POCETKA")
                .Not.Nullable();

            Map(x => x.DatumZavrsetka)
                .Column("DATUM_ZAVRSETKA");

            Map(x => x.UkupanBudzet)
                .Column("UKUPAN_BUDZET");

            Map(x => x.Status)
                .Column("STATUS")
                .Not.Nullable();

            Map(x => x.TipProjekta)
                .Column("TIP_PROJEKTA")
                .Not.Nullable();

            HasMany(x => x.RadniPaketi)
                .KeyColumn("ID_PROJEKTA")
                .Inverse()
                .Cascade.None();

            HasMany(x => x.Angazovanja)
                .KeyColumn("ID_PROJEKTA")
                .Inverse()
                .Cascade.None();

            HasMany(x => x.Rezultati)
                .KeyColumn("ID_PROJEKTA")
                .Inverse()
                .Cascade.None();

            HasMany(x => x.ObukeRadionice)
                .KeyColumn("ID_PROJEKTA")
                .Inverse()
                .Cascade.None();

            HasMany(x => x.DiseminacioneAktivnosti)
                .KeyColumn("ID_PROJEKTA")
                .Inverse()
                .Cascade.None();
        }
    }
}
