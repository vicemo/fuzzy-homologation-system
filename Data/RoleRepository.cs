using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using HOMOLOGATION_TOOL.Models;

namespace HOMOLOGATION_TOOL.Data
{
    public class RoleRepository
    {
        private readonly string _connectionString;

        public RoleRepository()
        {
            _connectionString = Database.GetConnectionString();
        }

        // 1. Obtener roles de usuario
        public List<string> GetUserRoles(string username)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                return conn.Query<string>(@"
                    SELECT R.ROLE_NAME
                    FROM HOM.SEC_USER_ROLES UR
                    INNER JOIN HOM.SEC_ROLES R 
                        ON R.ROLE_ID = UR.ROLE_ID
                    WHERE UPPER(UR.USERNAME) = UPPER(@username)

                ", new { username }).ToList();
            }
        }

        // ✅ 2. Obtener info del usuario (metadata)
        public List<UserRole> GetUserInfo(string username)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                return conn.Query<UserRole>(@"
                    SELECT 
                        UR.USERNAME AS Username,
                        UR.FULL_NAME AS FullName,
                        UR.EMAIL AS Email
                    FROM HOM.SEC_USER_ROLES UR
                    WHERE UPPER(UR.USERNAME) = UPPER(@username)
                ", new { username }).ToList();
            }
        }

        // ✅ 3. Obtener todos los roles
        public List<Role> GetAllRoles()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                return conn.Query<Role>(@"
                    SELECT 
                        ROLE_ID AS RoleId,
                        ROLE_NAME AS RoleName,
                        ROLE_DESC AS RoleDesc
                    FROM HOM.SEC_ROLES
                    ORDER BY ROLE_NAME
                ").ToList();
            }
        }

        // ✅ 4. Obtener usuarios con roles
        public List<UserRole> GetUsersWithRoles()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                return conn.Query<UserRole>(@"
                    SELECT 
                        UR.USERNAME AS Username,
                        UR.FULL_NAME AS FullName,
                        UR.EMAIL AS Email,
                        R.ROLE_ID AS RoleId,
                        R.ROLE_NAME AS RoleName
                    FROM HOM.SEC_USER_ROLES UR
                    INNER JOIN HOM.SEC_ROLES R 
                        ON R.ROLE_ID = UR.ROLE_ID
                    ORDER BY UR.USERNAME
                ").ToList();
            }
        }

        // ✅ 5. Asignar rol (con control de duplicados + normalización)
        public void AssignRole(string username, int roleId, string fullName, string email)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Execute(@"
                    IF NOT EXISTS (
                        SELECT 1 
                        FROM HOM.SEC_USER_ROLES
                        WHERE USERNAME = @username 
                          AND ROLE_ID = @roleId
                    )
                    INSERT INTO HOM.SEC_USER_ROLES (
                        USERNAME, ROLE_ID, FULL_NAME, EMAIL
                    )
                    VALUES (
                        @username, @roleId, @fullName, @email
                    )
                ", new
                {
                    username = username?.Trim(),
                    roleId,
                    fullName = fullName?.Trim(),
                    email = email?.Trim()
                });
            }
        }

        // ✅ 6. Quitar rol
        public void RemoveRole(string username, int roleId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Execute(@"
                    DELETE FROM HOM.SEC_USER_ROLES
                    WHERE USERNAME = @username 
                      AND ROLE_ID = @roleId
                ", new { username, roleId });
            }
        }
        public void UpdateUser(string username, int roleId, string fullName, string email)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Execute(@"
            UPDATE HOM.SEC_USER_ROLES
            SET 
                ROLE_ID = @roleId,
                FULL_NAME = @fullName,
                EMAIL = @email
            WHERE USERNAME = @username
        ", new
                {
                    username,
                    roleId,
                    fullName,
                    email
                });
            }
        }

    }
}