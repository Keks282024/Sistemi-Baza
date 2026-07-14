using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class FinansijskiIzvorMapiranje : ClassMap<FinansijskiIzvor>
    {
        public FinansijskiIzvorMapiranje()
        {
            Table("FINANSIJSKI_IZVOR");

            Id(x => x.IdFinansijskogIzvora)
                .Column("ID_FINANSIJSKOG_IZVORA")
                .GeneratedBy.Assigned();

            Map(x => x.Naziv)
                .Column("NAZIV")
                .Not.Nullable();

            Map(x => x.TipIzvora)
                .Column("TIP_IZVORA")
                .Not.Nullable();

            Map(x => x.Opis)
                .Column("OPIS")
                .CustomSqlType("CLOB");

            HasMany(x => x.Angazovanja)
                .KeyColumn("ID_FINANSIJSKOG_IZVORA")
                .Inverse()
                .Cascade.None();
        }
    }
}