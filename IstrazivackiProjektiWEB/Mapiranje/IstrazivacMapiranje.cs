using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class IstrazivacMapiranje : ClassMap<Istrazivac>
    {
        public IstrazivacMapiranje()
        {
            Table("ISTRAZIVAC");

            Id(x => x.IdOsobe)
                .Column("ID_OSOBE")
                .GeneratedBy.Assigned();

            Map(x => x.Orcid)
                .Column("ORCID");

            Map(x => x.NaucneOblasti)
                .Column("NAUCNE_OBLASTI")
                .CustomSqlType("CLOB");

            Map(x => x.IskustvoPrethodniProjekti)
                .Column("ISKUSTVO_PRETHODNI_PROJEKTI")
                .CustomSqlType("CLOB");
        }
    }
}