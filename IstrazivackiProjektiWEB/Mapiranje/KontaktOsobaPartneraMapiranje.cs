using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class KontaktOsobaPartneraMapiranje : ClassMap<KontaktOsobaPartnera>
    {
        public KontaktOsobaPartneraMapiranje()
        {
            Table("KONTAKT_OSOBA_PARTNERA");

            Id(x => x.IdKontaktOsobe)
                .Column("ID_KONTAKT_OSOBE")
                .GeneratedBy.Assigned();

            References(x => x.Partner)
                .Column("ID_PARTNERA")
                .Not.Nullable()
                .Cascade.None();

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

            Map(x => x.Pozicija)
                .Column("POZICIJA");
        }
    }
}