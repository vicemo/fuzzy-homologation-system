using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HOMOLOGATION_TOOL.Data;
using HOMOLOGATION_TOOL.Models;

namespace HOMOLOGATION_TOOL.Controllers
{
    public class HomeController : BaseController
    {
        //  MÉTODO PRIVADO PARA LIMPIAR USERNAME 
        private string GetUsername()
        {
            var fullUser = User.Identity.Name;

            if (string.IsNullOrEmpty(fullUser))
                return "";

            var username = fullUser.Contains("\\")
                ? fullUser.Split('\\')[1]
                : fullUser;

            return username.Trim().ToUpper(); // CLAVE PARA LA NORMALIZACION DEL USERNAME
        }



        public ActionResult Index()
        {
            var repo = new PendingRepository();
            var roleRepo = new RoleRepository();

            var username = GetUsername(); 

            var roles = roleRepo.GetUserRoles(username);
            var userInfo = roleRepo.GetUserInfo(username).FirstOrDefault();

            ViewBag.Roles = roles;
            ViewBag.FullName = userInfo?.FullName ?? username;
            ViewBag.Email = userInfo?.Email ?? "";

            var skips = Session["skips"] as List<int>;

            var model = repo.GetPending(skips);

            if (model != null)
            {
                ViewBag.Matches = repo.GetMatchesByFCC(model.fcc);
            }

            return View(model);
        }
        //FUNCION PARA SELECCIONAR EL MATCH 
        [HttpPost]
        public ActionResult SelectMatch(int fccDom, int fccCea)
        {
            var repo = new PendingRepository();

            repo.SaveManualMatch(fccDom, fccCea);

            return RedirectToAction("Index");
        }
        //PARA LA BUSQUEDA
        [HttpGet]
        public JsonResult Search(string term)
        {
            var repo = new PendingRepository();

            term = string.IsNullOrWhiteSpace(term) ? null : term;

            var results = repo.SearchCatalog(term);

            return Json(results, JsonRequestBehavior.AllowGet);
        }
        //BUSQUEDA MANUAL
        [HttpGet]
        public JsonResult SearchManual(string global, string fcc, string code, string name, string product, string desc, string size, string org, string mol)
        {
            var repo = new PendingRepository();
            var results = repo.SearchManual(global, fcc, code, name, product, desc, size, org, mol);

            return Json(results, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Review_homologados()
        {
            var repo = new PendingRepository();
            var roleRepo = new RoleRepository();

            var username = GetUsername(); 
            var roles = roleRepo.GetUserRoles(username);

            ViewBag.Roles = roles;
            ViewBag.UsuarioActual = username;

            var data = repo.GetHomologations();

            return View(data);
        }
        //ELIMINAR USUARIOS
        [HttpPost]
        public ActionResult Eliminar(int fccDom)
        {
            var roleRepo = new RoleRepository();

          
            var roles = roleRepo.GetUserRoles(GetUsername());

    
            if (string.IsNullOrEmpty(GetUsername()))
                return new HttpStatusCodeResult(403);

            var repo = new PendingRepository();

            repo.DeleteFromHomologationFinal(fccDom);

            TempData["Success"] = "Homologación eliminada correctamente";

            return RedirectToAction("Review_homologados");
        }

        //EJECUTAR EL AUTOMATCH
        [HttpPost]
        public JsonResult RunAutoMatch()
        {
            var roleRepo = new RoleRepository();

            var roles = roleRepo.GetUserRoles(GetUsername());

            if (!roles.Contains("ADMIN"))
                return Json(new { ok = false, error = "No autorizado" });

            var repo = new AutoMatchRepository();

            var result = repo.RunAutoMatchWithSummary(0.98m);

            return Json(new
            {
                totalProcesados = result.TotalProcesados,
                totalMatch = result.TotalMatch
            });
        }

        //TRAE TODOS LOS HOMOLOGADOS, LA LISTA

        [HttpGet]
        public JsonResult GetHomologados()
        {
            var repo = new PendingRepository();

            var data = repo.GetHomologations();

            return Json(new { data }, JsonRequestBehavior.AllowGet);
        }
        //ESTO SIRVE PARA EL UPDATE ES DECIR ACTUALIZAR O APROBAR EN BASE A LOS ROLES SI SOS ADMIN Y REVIEWER PUEDES APROBAR
        [HttpPost]
        public JsonResult ApplyChanges()
        {
            var roleRepo = new RoleRepository();

            var roles = roleRepo.GetUserRoles(GetUsername());

            if (!roles.Contains("ADMIN") && !roles.Contains("REVIEWER"))
            {
                return Json(new { ok = false, error = "No autorizado" });
            }

            var repo = new UpdateRepository();

            var result = repo.ApplyUpdate();

            return Json(new
            {
                ok = true,
                total = result.Total_Homologados,
                modo = result.Modo_Ejecucion
            });
        }
        //APROBACION POR PRODUCTO INDIVIDUAL
        [HttpPost]
        public JsonResult UpdateIndividual(int fcc)
        {
            var roleRepo = new RoleRepository();

            var roles = roleRepo.GetUserRoles(GetUsername());

            if (!roles.Contains("ADMIN") && !roles.Contains("REVIEWER"))
            {
                return Json(new { ok = false, error = "No autorizado" });
            }

            var repo = new UpdateRepository();

            repo.UpdateIndividual(fcc);

            return Json(new { ok = true });
        }
        //PARA PASAR AL SIGIUENTE
        [HttpPost]
        public JsonResult SkipRegistro(int fcc)
        {
            var skips = Session["skips"] as List<int> ?? new List<int>();

            if (!skips.Contains(fcc))
                skips.Add(fcc);

            Session["skips"] = skips;

            return Json(new { ok = true });
        }

        public ActionResult TestUser()
        {
            return Content("USER: " + (User.Identity.Name ?? "NULL"));
        }

        //EJECUTAR los posibles matches
        [HttpPost]
        public JsonResult PosiblesMatches()
        {
            var roleRepo = new RoleRepository();
            var roles = roleRepo.GetUserRoles(GetUsername());

            if (!roles.Contains("ADMIN") && !roles.Contains("REVIEWER"))
            {
                return Json(new { ok = false, error = "No autorizado" });
            }

            var repo = new PosiblesMatchesRepository();

            // ejecutar en background
            System.Threading.Tasks.Task.Run(() =>
            {
                repo.EjecutarProceso();
            });

            return Json(new { ok = true, message = "Proceso iniciado ✅" });
        }


    }
}
