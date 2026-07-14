using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class RezultatPartnerMapiranje : ClassMap<RezultatPartner>
    {
        public RezultatPartnerMapiranje()
        {
            Table("REZULTAT_PARTNER");

            CompositeId()
                .KeyReference(x => x.Rezultat, "ID_REZULTATA")
                .KeyReference(x => x.Partner, "ID_PARTNERA");

            Map(x => x.Uloga)
                .Column("ULOGA");
        }
    }
}