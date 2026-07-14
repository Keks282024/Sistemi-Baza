using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class UcesceNaObuciMapiranje : ClassMap<UcesceNaObuci>
    {
        public UcesceNaObuciMapiranje()
        {
            Table("UCESCE_NA_OBUCI");

            CompositeId()
                .KeyReference(x => x.Obuka, "ID_OBUKE")
                .KeyReference(x => x.Osoba, "ID_OSOBE")
                .KeyProperty(x => x.Uloga, "ULOGA");
        }
    }
}