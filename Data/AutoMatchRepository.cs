using System.Data.SqlClient;
using Dapper;
using HOMOLOGATION_TOOL.Models;
using System.Collections.Generic;
using System.Linq;                //  .ToList()
using System.Data;

namespace HOMOLOGATION_TOOL.Data
{
    public class AutoMatchRepository
    {
        private readonly string _connectionString;

        public AutoMatchRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        //// ✅ SOLO ejecuta el SP
        //public void RunAutoMatch(decimal scoreMin)
        //{
        //    using (var connection = new SqlConnection(_connectionString))
        //    {
        //        connection.Execute(@"
        //            EXEC HOM.SP_HOMOLOGACION_GENERAL 
        //                @modo = 'AUTO',
        //                @score_min = @score
        //        ", new { score = scoreMin });
        //    }
        //}

        // ✅ Trae los registros reales insertados
        public List<AutoMatchResult> GetLastAutoMatches(decimal scoreMin)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                return connection.Query<AutoMatchResult>(@"
                    SELECT
                        H.FCC_DOM,
                        H.FCC_CEA,
                        H.PACKCODE,

                        P.pack_name,
                        P.product,
                        P.org_name,

                        H.MATCH_SCORE,
                        H.DECISION_TYPE

                    FROM HOM.HOMOLOGACION_FINAL H

                    LEFT JOIN [L1_SUBNATIONALSALES_INPUT].[M].[PACK] P
                        ON P.fcc = H.FCC_DOM
                       AND P.ctry_group = 'DOM'

                    WHERE NOT EXISTS (
                        SELECT 1 
                        FROM dbo.MASTER_PRODUCTOS MP
                        WHERE MP.FCC_COD = H.FCC_DOM
                          AND MP.STATUSHM = 1
                    )
                    AND H.MATCH_SCORE >= @score
                    AND H.DECISION_TYPE = 'AUTO'

                    ORDER BY H.HM_DATE DESC
                ", new { score = scoreMin }).ToList();
            }
        }

        // Revertir uno
        public void RevertSingle(int fccDom)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(@"
                    DELETE FROM HOM.HOMOLOGACION_FINAL
                    WHERE FCC_DOM = @fcc
                    AND DECISION_TYPE = 'AUTO'
                ", new { fcc = fccDom });
            }
        }
        public (int TotalProcesados, int TotalMatch) RunAutoMatchWithSummary(decimal threshold)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = connection.QueryFirstOrDefault<dynamic>(
                    "HOM.SP_HOMOLOGACION_GENERAL",
                    new
                    {
                        modo = "AUTO",
                        usuario = "WEB_APP",
                        score_min = threshold 
            },
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 300
                );

                return (
                    TotalProcesados: result?.TotalProcesados ?? 0,
                    TotalMatch: result?.TotalMatch ?? 0
                );
            }
        }


    }
}
