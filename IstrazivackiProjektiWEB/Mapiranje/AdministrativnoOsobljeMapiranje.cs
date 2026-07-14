using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class AdministrativnoOsobljeMapiranje : ClassMap<AdministrativnoOsoblje>
    {
        public AdministrativnoOsobljeMapiranje()
        {
            Table("ADMINISTRATIVNO_OSOBLJE");

            Id(x => x.IdOsobe)
                .Column("ID_OSOBE")
                .GeneratedBy.Assigned();

            Map(x => x.Pozicija)
                .Column("POZICIJA");
        }
    }
}