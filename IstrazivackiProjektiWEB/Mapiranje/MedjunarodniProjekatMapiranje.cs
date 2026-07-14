using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class MedjunarodniProjekatMapiranje : ClassMap<MedjunarodniProjekat>
    {
        public MedjunarodniProjekatMapiranje()
        {
            Table("MEDJUNARODNI_PROJEKAT");

            Id(x => x.IdProjekta)
                .Column("ID_PROJEKTA")
                .GeneratedBy.Assigned();

            Map(x => x.Poziv)
                .Column("POZIV");

            Map(x => x.GrantAgreementBroj)
                .Column("GRANT_AGREEMENT_BROJ");

            References(x => x.KoordinatorskaInstitucija)
                .Column("ID_KOORDINATORSKE_INSTITUCIJE")
                .Cascade.None();
        }
    }
}