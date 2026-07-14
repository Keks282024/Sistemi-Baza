using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class SpoljniSaradnikMapiranje : ClassMap<SpoljniSaradnik>
    {
        public SpoljniSaradnikMapiranje()
        {
            Table("SPOLJNI_SARADNIK");

            Id(x => x.IdOsobe)
                .Column("ID_OSOBE")
                .GeneratedBy.Assigned();

            Map(x => x.TipSaradnje)
                .Column("TIP_SARADNJE");
        }
    }
}