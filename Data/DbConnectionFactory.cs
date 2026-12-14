using System.Configuration;
using System.Data.SqlClient;

namespace AdoNetDataService.Data
{
    public static class DbConnectionFactory
    {
        public static SqlConnection Create()
        {
            var settings = ConfigurationManager.ConnectionStrings["DefaultConnection"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                throw new ConfigurationErrorsException("DefaultConnection is missing from Web.config.");
            return new SqlConnection(settings.ConnectionString);
        }
    }
}
