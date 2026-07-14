using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class UcescePartneraNaProjektuMapiranje : ClassMap<UcescePartneraNaProjektu>
    {
        public UcescePartneraNaProjektuMapiranje()
        {
            Table("UCESCE_PARTNERA_NA_PROJEKTU");

            CompositeId()
                .KeyReference(x => x.Projekat, "ID_PROJEKTA")
                .KeyReference(x => x.Partner, "ID_PARTNERA");

            Map(x => x.UlogaNaProjektu)
                .Column("ULOGA_NA_PROJEKTU");

            Map(x => x.DatumOd)
                .Column("DATUM_OD");

            Map(x => x.DatumDo)
                .Column("DATUM_DO");
        }
    }
}