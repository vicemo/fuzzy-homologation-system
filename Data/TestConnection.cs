using System;
using System.Data.SqlClient;

namespace HOMOLOGATION_TOOL.Data
{
    public class TestConnection
    {
        public static bool CanConnect()
        {
            try
            {
                using (var connection = new SqlConnection(Database.GetConnectionString()))
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error real de conexión: " + ex.Message);
            }

        }
    }
}
