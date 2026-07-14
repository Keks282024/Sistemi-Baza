using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class PartnerMapiranje : ClassMap<Partner>
    {
        public PartnerMapiranje()
        {
            Table("PARTNER");

            Id(x => x.IdPartnera)
                .Column("ID_PARTNERA")
                .GeneratedBy.Assigned();

            Map(x => x.Naziv)
                .Column("NAZIV")
                .Not.Nullable();

            Map(x => x.Drzava)
                .Column("DRZAVA");

            Map(x => x.Grad)
                .Column("GRAD");

            Map(x => x.TipOrganizacije)
                .Column("TIP_ORGANIZACIJE")
                .Not.Nullable();

            Map(x => x.Adresa)
                .Column("ADRESA");

            Map(x => x.Telefon)
                .Column("TELEFON");

            Map(x => x.Email)
                .Column("EMAIL");

            HasMany(x => x.KontaktOsobe)
                .KeyColumn("ID_PARTNERA")
                .Inverse()
                .Cascade.None();
        }
    }
}