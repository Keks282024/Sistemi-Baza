using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class DoktorandMapiranje : ClassMap<Doktorand>
    {
        public DoktorandMapiranje()
        {
            Table("DOKTORAND");

            Id(x => x.IdOsobe)
                .Column("ID_OSOBE")
                .GeneratedBy.Assigned();

            Map(x => x.StudijskiProgram)
                .Column("STUDIJSKI_PROGRAM");

            Map(x => x.TemaRada)
                .Column("TEMA_RADA");

            References(x => x.Mentor)
                .Column("ID_MENTORA")
                .Cascade.None();
        }
    }
}