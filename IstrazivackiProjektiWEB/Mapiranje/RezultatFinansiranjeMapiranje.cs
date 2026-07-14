using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class RezultatFinansiranjeMapiranje : ClassMap<RezultatFinansiranje>
    {
        public RezultatFinansiranjeMapiranje()
        {
            Table("REZULTAT_FINANSIRANJE");

            CompositeId()
                .KeyReference(x => x.Rezultat, "ID_REZULTATA")
                .KeyReference(x => x.FinansijskiIzvor, "ID_FINANSIJSKOG_IZVORA");

            Map(x => x.Iznos)
                .Column("IZNOS");

            Map(x => x.Napomena)
                .Column("NAPOMENA");
        }
    }
}