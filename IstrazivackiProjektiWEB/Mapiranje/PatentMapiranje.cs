using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class PatentMapiranje : ClassMap<Patent>
    {
        public PatentMapiranje()
        {
            Table("PATENT");

            Id(x => x.IdRezultata)
                .Column("ID_REZULTATA")
                .GeneratedBy.Assigned();

            Map(x => x.BrojPatenta)
                .Column("BROJ_PATENTA");

            Map(x => x.DatumPrijave)
                .Column("DATUM_PRIJAVE");

            Map(x => x.DatumOdobrenja)
                .Column("DATUM_ODOBRENJA");

            Map(x => x.StatusPatenta)
                .Column("STATUS_PATENTA");
        }
    }
}