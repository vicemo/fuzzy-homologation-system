using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.SqlClient;
using Dapper;


namespace HOMOLOGATION_TOOL.Data
{
    public class PosiblesMatchesRepository
    {

        private readonly string _connectionString;

        public PosiblesMatchesRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        public void EjecutarProceso()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Execute("EXEC [HOM].[SP_GENERAR_SCORE_POSIBLES_MATCHES]");
            }
        }

    }
}