using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class DatasetMapiranje : ClassMap<Dataset>
    {
        public DatasetMapiranje()
        {
            Table("DATASET");

            Id(x => x.IdRezultata)
                .Column("ID_REZULTATA")
                .GeneratedBy.Assigned();

            Map(x => x.Doi)
                .Column("DOI");

            Map(x => x.FormatPodataka)
                .Column("FORMAT_PODATAKA");

            Map(x => x.LokacijaPodataka)
                .Column("LOKACIJA_PODATAKA");

            Map(x => x.Velicina)
                .Column("VELICINA");

            Map(x => x.Licenca)
                .Column("LICENCA");
        }
    }
}