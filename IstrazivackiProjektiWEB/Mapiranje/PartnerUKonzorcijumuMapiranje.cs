using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class PartnerUKonzorcijumuMapiranje : ClassMap<PartnerUKonzorcijumu>
    {
        public PartnerUKonzorcijumuMapiranje()
        {
            Table("PARTNER_U_KONZORCIJUMU");

            CompositeId()
                .KeyReference(x => x.KonzorcioniUgovor, "ID_UGOVORA")
                .KeyReference(x => x.Partner, "ID_PARTNERA");

            Map(x => x.UlogaUKonzorcijumu)
                .Column("ULOGA_U_KONZORCIJUMU");
        }
    }
}