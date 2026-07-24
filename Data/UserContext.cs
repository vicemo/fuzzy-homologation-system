using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using HOMOLOGATION_TOOL.Models;

namespace HOMOLOGATION_TOOL.Data
{
    public class UserContext
    {

        private readonly RoleRepository _repo;

        public UserContext()
        {
            _repo = new RoleRepository();
        }

        // ✅ Username limpio
        public string GetUsername(string rawUsername)
        {
            if (string.IsNullOrEmpty(rawUsername))
                return "";

            if (rawUsername.Contains("\\"))
                return rawUsername.Split('\\')[1];

            return rawUsername;
        }

        // ✅ Roles del usuario
        public List<string> GetRoles(string rawUsername)
        {
            var username = GetUsername(rawUsername);
            return _repo.GetUserRoles(username);
        }

        // ✅ Info usuario
        public UserRole GetUserInfo(string rawUsername)
        {
            var username = GetUsername(rawUsername);
            return _repo.GetUserInfo(username).FirstOrDefault();
        }
    }

}