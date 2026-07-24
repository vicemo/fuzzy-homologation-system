using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HOMOLOGATION_TOOL.Data;
using HOMOLOGATION_TOOL.Models;

namespace HOMOLOGATION_TOOL.Controllers
{
    public class AdminController : BaseController
    {
        private readonly RoleRepository _repo;

        public AdminController()
        {
            _repo = new RoleRepository();
        }

        //  Método correcto para obtener usuario desde Windows Auth
        private string GetUsername()
        {
            var fullUser = User.Identity.Name;

            if (string.IsNullOrEmpty(fullUser))
                return "";

            var username = fullUser.Contains("\\")
                ? fullUser.Split('\\')[1]
                : fullUser;

            return username.Trim().ToUpper();
        }

        //  Pantalla principal Admin
        public ActionResult Index()
        {
            var username = GetUsername();

            var roles = _repo.GetUserRoles(username);

            if (roles == null || !roles.Any(r => r.Trim().ToUpper() == "ADMIN"))
            {
                return RedirectToAction("Index", "Home");
            }

            var users = _repo.GetUsersWithRoles();
            var allRoles = _repo.GetAllRoles();
            var userInfo = _repo.GetUserInfo(username).FirstOrDefault();

            ViewBag.Users = users;
            ViewBag.AllRoles = allRoles;
            ViewBag.CurrentRoles = roles;
            ViewBag.FullName = userInfo?.FullName ?? username;
            ViewBag.Email = userInfo?.Email ?? "";

            return View();
        }

        //  Asignar rol
        [HttpPost]
        public ActionResult AssignRole(string username, int roleId, string fullName, string email)
        {
            var currentUser = GetUsername();

            var roles = _repo.GetUserRoles(currentUser);

            if (!roles.Any(r => r.Trim().ToUpper() == "ADMIN"))
                return new HttpStatusCodeResult(403);

            _repo.AssignRole(username, roleId, fullName, email);

            return RedirectToAction("Index");
        }

        //  Quitar rol
        [HttpPost]
        public ActionResult RemoveRole(string username, int roleId)
        {
            var currentUser = GetUsername();

            var roles = _repo.GetUserRoles(currentUser);

            if (!roles.Any(r => r.Trim().ToUpper() == "ADMIN"))
                return new HttpStatusCodeResult(403);

            _repo.RemoveRole(username, roleId);

            return RedirectToAction("Index");
        }

        //  Actualizar usuario
        [HttpPost]
        public ActionResult UpdateUser(string username, int roleId, string fullName, string email)
        {
            var currentUser = GetUsername();

            var roles = _repo.GetUserRoles(currentUser);

            if (!roles.Any(r => r.Trim().ToUpper() == "ADMIN"))
                return new HttpStatusCodeResult(403);

            _repo.UpdateUser(username, roleId, fullName, email);

            return RedirectToAction("Index");
        }
    }
}
