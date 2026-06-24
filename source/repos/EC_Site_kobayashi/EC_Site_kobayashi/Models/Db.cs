using System.Configuration;

namespace EC_Site_kobayashi.Models
{
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["DB"]
                    .ConnectionString;
            }
        }
    }
}