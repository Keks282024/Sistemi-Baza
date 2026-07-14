using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using IstrazivackiProjekti.Mapiranja;

namespace IstrazivackiProjekti.Database
{
    public static class DataLayer
    {
        private static NHibernate.ISessionFactory? _sessionFactory;

        private static NHibernate.ISessionFactory SessionFactory
        {
            get
            {
                if (_sessionFactory == null)
                {
                    _sessionFactory = CreateSessionFactory();
                }

                return _sessionFactory;
            }
        }

        private static NHibernate.ISessionFactory CreateSessionFactory()
        {
            try
            {
                var connectionString =
                    "Data Source=gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;" +
                    "User Id=S19667;" +
                    "Password=Ceduljica12;";

                return Fluently.Configure()
                    .Database(
                        OracleManagedDataClientConfiguration.Oracle10
                            .ConnectionString(connectionString)
                            .ShowSql()
                    )
                    .Mappings(m =>
                    {
                        m.FluentMappings.AddFromAssemblyOf<ProjekatMapiranje>();
                    })
                    .BuildSessionFactory();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public static NHibernate.ISession GetSession()
        {
            return SessionFactory.OpenSession();
        }
    }
}