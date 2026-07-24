using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;

namespace HOMOLOGATION_TOOL.Data
{
    public class Database
    {

        public static string GetConnectionString()
        {
            return ConfigurationManager
                .ConnectionStrings["DefaultConnection"]
                .ConnectionString;
        }

    }
}