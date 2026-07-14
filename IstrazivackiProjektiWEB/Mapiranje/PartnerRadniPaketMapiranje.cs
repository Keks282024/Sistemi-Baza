using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class PartnerRadniPaketMapiranje : ClassMap<PartnerRadniPaket>
    {
        public PartnerRadniPaketMapiranje()
        {
            Table("PARTNER_RADNI_PAKET");

            CompositeId()
                .KeyReference(x => x.Partner, "ID_PARTNERA")
                .KeyReference(x => x.RadniPaket, "ID_RADNOG_PAKETA");

            Map(x => x.Uloga)
                .Column("ULOGA");
        }
    }
}