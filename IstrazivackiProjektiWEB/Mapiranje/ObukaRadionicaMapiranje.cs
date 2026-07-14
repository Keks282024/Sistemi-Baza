using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;
using IstrazivackiProjekti.Entiteti;

namespace IstrazivackiProjekti.Mapiranja
{
    public class ObukaRadionicaMapiranje : ClassMap<ObukaRadionica>
    {
        public ObukaRadionicaMapiranje()
        {
            Table("OBUKA_RADIONICA");

            Id(x => x.IdObuke)
                .Column("ID_OBUKE")
                .GeneratedBy.Assigned();

            References(x => x.Projekat)
                .Column("ID_PROJEKTA")
                .Not.Nullable()
                .Cascade.None();

            Map(x => x.Tema)
                .Column("TEMA")
                .Not.Nullable();

            Map(x => x.DatumOd)
                .Column("DATUM_OD")
                .Not.Nullable();

            Map(x => x.DatumDo)
                .Column("DATUM_DO")
                .Not.Nullable();

            Map(x => x.Materijali)
                .Column("MATERIJALI")
                .CustomSqlType("CLOB");

            Map(x => x.Evaluacija)
                .Column("EVALUACIJA")
                .CustomSqlType("CLOB");

            HasMany(x => x.Ucesnici)
                .KeyColumn("ID_OBUKE")
                .Inverse()
                .Cascade.None();
        }
    }
}