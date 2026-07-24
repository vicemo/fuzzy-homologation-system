using System.Data.SqlClient;
using Dapper;
using HOMOLOGATION_TOOL.Models;
using System.Collections.Generic;   
using System.Linq;                //  .ToList()
using System.Data;


namespace HOMOLOGATION_TOOL.Data
{
    public class PendingRepository
    {
        private readonly string _connectionString;

        public PendingRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        //AQUI SE LE AGREGO LA OPCION DE PASAR A SIGUIENTE CUANDO NO SE ENCUENTRE Y DEJARLO DE ULTIMO
        public PendingRecord GetPending(List<int> skips)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var hasSkips = skips != null && skips.Any();
                var parameters = new
                {
                    skips = hasSkips ? skips : new List<int> { -1 },
                    useSkips = hasSkips ? 1 : 0
                };

                // ✅ 1. PRIORIDAD: CON MATCH
                var result = connection.QueryFirstOrDefault<PendingRecord>(
                    @"
            SELECT TOP 1 
                   P.[ctry_group],
                   P.[fcc],
                   P.[pack_code],
                   P.[pack_name],
                   P.[product],
                   P.[pack_generic_desc],
                   P.[pack_size],
                   P.org_name AS Manufacturer,
                   P.moleculas
            FROM dbo.VW_NDF_DOM_PENDIENTES_HM P
            INNER JOIN (
                SELECT DISTINCT FCC_DOM
                FROM HOM.MATCH
            ) M
                ON M.FCC_DOM = P.fcc
            WHERE NOT EXISTS (
                SELECT 1
                FROM HOM.HOMOLOGACION_FINAL H
                WHERE H.FCC_DOM = P.fcc
            )
            AND (@useSkips = 0 OR P.fcc NOT IN @skips)
            ORDER BY P.fcc
            ",
                    parameters,
                    commandTimeout: 60
                );

                //  2. FALLBACK: SIN MATCH
                if (result == null)
                {
                    result = connection.QueryFirstOrDefault<PendingRecord>(
                        @"
                SELECT TOP 1 
                       P.[ctry_group],
                       P.[fcc],
                       P.[pack_code],
                       P.[pack_name],
                       P.[product],
                       P.[pack_generic_desc],
                       P.[pack_size],
                       P.org_name AS Manufacturer,
                       P.moleculas
                FROM dbo.VW_NDF_DOM_PENDIENTES_HM P
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM HOM.HOMOLOGACION_FINAL H
                    WHERE H.FCC_DOM = P.fcc
                )
                ORDER BY P.fcc
                ",
                        commandTimeout: 60
                    );
                }

                return result;
            }
        }

        public List<MatchResult> GetMatchesByFCC(int fccDom)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = connection.Query<MatchResult>(
                    @"SELECT top 50    'CEA' [ctry_group],
                
                  m.fcc_Cea,
                  m.pack_code_Cea,
                  m.pack_name_Cea,
				  M.product,
				  M.pack_generic_desc,
				  M.pack_size,
                  m.org_name_cea Manufacturer,
				  ISNULL(s.SUBS_DESC, '') AS Moleculas,
                  m.Match_Score
              FROM HOM.MATCH m
			  LEFT JOIN (
    SELECT FCC, MAX(SUBS_DESC) AS SUBS_DESC
    FROM [L1_SUBNATIONALSALES_DV].DBO.SUBS_DESC_COMPLETE

    GROUP BY FCC
) s ON m.fcc_cea = s.FCC
              WHERE fcc_Dom = @fcc
              ORDER BY Match_Score DESC",
                    new { fcc = fccDom }
                );

                return result.ToList();
            }
        }

        public void SaveManualMatch(int fccDom, int fccCea)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    "HOM.SP_HOMOLOGACION_GENERAL",
                    new
                    {
                        modo = "MANUAL",
                        fcc_dom = fccDom,
                        fcc_cea = fccCea,
                        usuario = "WEB_APP" 
            },
                    commandType: CommandType.StoredProcedure
                );
            }
        }
        //BUSQUEDA MANUAl
        public List<MatchResult> SearchCatalog(string searchText)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                searchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText;

                var result = connection.Query<MatchResult>(
                    @"
        SELECT TOP 50
            fcc AS fcc_Cea,
            pack_code AS pack_code_Cea,
            pack_name AS pack_name_Cea,
            product,
            pack_generic_desc,
            pack_size,
            org_name AS Manufacturer,
            moleculas

        FROM dbo.VW_NDF_CEA_CATALOGO_HM

        WHERE
            (@search IS NULL OR
                CAST(fcc AS VARCHAR) LIKE @search
                OR pack_name LIKE @search
                OR product LIKE @search
                OR pack_generic_desc LIKE @search
                OR org_name LIKE @search
                OR moleculas LIKE @search
            )

        ORDER BY pack_name
        ",
                new { search = "%" + searchText + "%" });

                return result.ToList();
            }
        }

        public List<CatalogBusqueda> SearchManual(string global, string fcc, string code, string name, string product, string desc, string size, string org, string mol)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = connection.Query<CatalogBusqueda>(
        @"
SELECT TOP 50
    fcc AS fcc_Cea,
    pack_code AS pack_code_Cea,
    pack_name AS pack_name_Cea,
    product,
    pack_generic_desc,
    pack_size,
    org_name AS Manufacturer,
    moleculas

FROM dbo.VW_NDF_CEA_CATALOGO_HM

WHERE

-- GLOBAL
(
    @global IS NULL OR @global = '' OR
    CAST(fcc AS VARCHAR) LIKE '%' + @global + '%' OR
    pack_code LIKE '%' + @global + '%' OR
    pack_name LIKE '%' + @global + '%' OR
    product LIKE '%' + @global + '%' OR
    pack_generic_desc LIKE '%' + @global + '%' OR
    pack_size LIKE '%' + @global + '%' OR
    org_name LIKE '%' + @global + '%' OR
    moleculas LIKE '%' + @global + '%'
)

AND (@fcc IS NULL OR CAST(fcc AS VARCHAR) LIKE '%' + @fcc + '%')
AND (@code IS NULL OR pack_code LIKE '%' + @code + '%')
AND (@name IS NULL OR pack_name LIKE '%' + @name + '%')
AND (@product IS NULL OR product LIKE '%' + @product + '%')
AND (@desc IS NULL OR pack_generic_desc LIKE '%' + @desc + '%')
AND (@size IS NULL OR pack_size LIKE '%' + @size + '%')
AND (@org IS NULL OR org_name LIKE '%' + @org + '%')
AND (@mol IS NULL OR moleculas LIKE '%' + @mol + '%')

ORDER BY pack_name
",
        new { global, fcc, code, name, product, desc, size, org, mol });

                return result.ToList();
            }
        }

        //En esta parte excluyo mostrar los que ya estan homologados
        public List<HomologationResult> GetHomologations()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var result = connection.Query<HomologationResult>(
        @"
SELECT 
    H.FCC_DOM,
    H.FCC_CEA,

    -- PACKCODE
    H.DOM_ORIG_PACKCODE AS PACKCODE_DOM,
    H.CEA_ORIG_PACKCODE AS PACKCODE_CEA,

    -- PACK NAME
    PDOM.pack_name AS PACKNAME_DOM,
    PCEA.pack_name AS PACKNAME_CEA,

    -- ORG
    PDOM.org_name AS ORG_DOM,
    PCEA.org_name AS ORG_CEA,

    H.MATCH_SCORE,
    H.DECISION_TYPE

FROM HOM.HOMOLOGACION_FINAL H

LEFT JOIN [L1_SUBNATIONALSALES_INPUT].[M].[PACK] PDOM
    ON PDOM.fcc = H.FCC_DOM
    AND PDOM.ctry_group = 'DOM'

LEFT JOIN [L1_SUBNATIONALSALES_INPUT].[M].[PACK] PCEA
    ON PCEA.fcc = H.FCC_CEA
    AND PCEA.ctry_group = 'CA'

WHERE H.STATUS = 'PENDING'

ORDER BY H.HM_DATE DESC
"
                );

                return result.ToList();
            }
        }
        //elimina los ya homologados antes de hacer el update final 
        public void DeleteFromHomologationFinal(int fccDom)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(
                    @"
            DELETE FROM HOM.HOMOLOGACION_FINAL
            WHERE FCC_DOM = @fccDom
            ",
                    new { fccDom }
                );
            }
        }




    }
}