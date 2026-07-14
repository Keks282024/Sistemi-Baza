using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class PublikacijaMapiranje : ClassMap<Publikacija>
    {
        public PublikacijaMapiranje()
        {
            Table("PUBLIKACIJA");

            Id(x => x.IdRezultata)
                .Column("ID_REZULTATA")
                .GeneratedBy.Assigned();

            Map(x => x.Doi)
                .Column("DOI");

            Map(x => x.NazivIzvora)
                .Column("NAZIV_IZVORA");

            Map(x => x.GodinaObjave)
                .Column("GODINA_OBJAVE");

            Map(x => x.IsbnIssn)
                .Column("ISBN_ISSN");
        }
    }
}