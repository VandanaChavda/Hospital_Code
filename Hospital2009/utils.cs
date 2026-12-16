using System;
using System.Configuration;

namespace Hospital2009
{
    class Utils
    {
        public static string BuildConnectionString()
        {
            try
            {
                string cnstr = ConfigurationManager.ConnectionStrings["Hospital2009.Properties.Settings.Hospital2009ConnectionString"].ConnectionString;
                return cnstr;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
