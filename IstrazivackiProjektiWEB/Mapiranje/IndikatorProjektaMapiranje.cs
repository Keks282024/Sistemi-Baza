using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class IndikatorProjektaMapiranje : ClassMap<IndikatorProjekta>
    {
        public IndikatorProjektaMapiranje()
        {
            Table("INDIKATOR_PROJEKTA");

            Id(x => x.IdIndikatora)
                .Column("ID_INDIKATORA")
                .GeneratedBy.Assigned();

            References(x => x.MedjunarodniProjekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.Naziv)
                .Column("NAZIV")
                .Not.Nullable();

            Map(x => x.Opis)
                .Column("OPIS")
                .CustomSqlType("CLOB");

            Map(x => x.CiljnaVrednost)
                .Column("CILJNA_VREDNOST");

            Map(x => x.OstvarenaVrednost)
                .Column("OSTVARENA_VREDNOST");

            Map(x => x.JedinicaMere)
                .Column("JEDINICA_MERE");
        }
    }
}