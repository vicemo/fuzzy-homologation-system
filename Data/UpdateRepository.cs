using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.SqlClient;
using Dapper;
using HOMOLOGATION_TOOL.Models;


namespace HOMOLOGATION_TOOL.Data
{
    public class UpdateRepository
    {

        private readonly string _connectionString;

        public UpdateRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        public UpdateResult ApplyUpdate()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.QueryFirstOrDefault<UpdateResult>(@"
            EXEC HOM.SP_HOMOLOGACION_GENERAL
                @modo = 'UPDATE'
        ");
            }
        }


        //esto sirve para aplicar la actualizacion de forma singular
        public void UpdateIndividual(int fccDom)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(@"
            EXEC HOM.SP_HOMOLOGACION_GENERAL
                @modo = 'UPDATE',
                @fcc_dom = @fcc
        ", new { fcc = fccDom });
            }
        }
    }
}