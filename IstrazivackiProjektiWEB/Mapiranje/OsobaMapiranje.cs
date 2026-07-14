using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class OsobaMapiranje : ClassMap<Osoba>
    {
        public OsobaMapiranje()
        {
            Table("OSOBA");

            Id(x => x.IdOsobe)
                .Column("ID_OSOBE")
                .GeneratedBy.Assigned();

            Map(x => x.Ime)
                .Column("IME")
                .Not.Nullable();

            Map(x => x.Prezime)
                .Column("PREZIME")
                .Not.Nullable();

            Map(x => x.Email)
                .Column("EMAIL");

            Map(x => x.Telefon)
                .Column("TELEFON");

            Map(x => x.ZvanjeIliUloga)
                .Column("ZVANJE_ILI_ULOGA");

            Map(x => x.OblastEkspertize)
                .Column("OBLAST_EKSPERTIZE");

            References(x => x.Afilijacija)
                .Column("ID_AFILIJACIJE")
                .Cascade.None();

            Map(x => x.StatusAngazovanja)
                .Column("STATUS_ANGAZOVANJA")
                .Not.Nullable();

            HasMany(x => x.Angazovanja)
                .KeyColumn("ID_OSOBE")
                .Inverse()
                .Cascade.None();
        }
    }
}