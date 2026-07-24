using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using Dapper;
using HOMOLOGATION_TOOL.Models;

namespace HOMOLOGATION_TOOL.Data
{
    public class ReviewRepository
    {

        private readonly string _connectionString;

        public ReviewRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        public List<ReviewItem> GetAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = @"
            SELECT 
                ctry_group,
                fcc,
                pack_code,
                pack_name,
                product,
                pack_generic_desc,
                pack_size,
                org_name
            FROM HOM.HOMOLOGACION_REVIEW
            ORDER BY created_at DESC
        ";

                return connection.Query<ReviewItem>(sql).ToList();
            }
        }


        public void Insert(ReviewItem item)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                //  evita duplicados
                var exists = connection.ExecuteScalar<int>(@"
            SELECT COUNT(1)
            FROM HOM.HOMOLOGACION_REVIEW
            WHERE fcc = @fcc
        ", new { item.fcc });

                if (exists > 0) return;

                connection.Execute(@"
            INSERT INTO HOM.HOMOLOGACION_REVIEW
            (ctry_group, fcc, pack_code, pack_name, product, pack_generic_desc, pack_size, org_name)
            VALUES
            (@ctry_group, @fcc, @pack_code, @pack_name, @product, @pack_generic_desc, @pack_size, @org_name)
        ", item);
            }
        }

        public void Delete(int fcc)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(@"
                DELETE FROM HOM.HOMOLOGACION_REVIEW
                WHERE fcc = @fcc
            ", new { fcc });
            }
        }
        //para evitar duplicados
        public bool Exists(int fcc)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.ExecuteScalar<int>(@"
            SELECT COUNT(1)
            FROM HOM.HOMOLOGACION_REVIEW
            WHERE fcc = @fcc
        ", new { fcc }) > 0;
            }
        }
    }
}