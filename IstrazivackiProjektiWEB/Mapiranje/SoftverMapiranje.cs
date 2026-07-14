using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class SoftverMapiranje : ClassMap<Softver>
    {
        public SoftverMapiranje()
        {
            Table("SOFTVER");

            Id(x => x.IdRezultata)
                .Column("ID_REZULTATA")
                .GeneratedBy.Assigned();

            Map(x => x.Verzija)
                .Column("VERZIJA");

            Map(x => x.RepozitorijumUrl)
                .Column("REPOZITORIJUM_URL");

            Map(x => x.Licenca)
                .Column("LICENCA");

            Map(x => x.Tehnologija)
                .Column("TEHNOLOGIJA");
        }
    }
}