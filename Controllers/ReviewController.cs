using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HOMOLOGATION_TOOL.Data;
using HOMOLOGATION_TOOL.Models;

//  Excel
using OfficeOpenXml;
using System.IO;

namespace HOMOLOGATION_TOOL.Controllers
{
    public class ReviewController : BaseController
    {
        // =========================================
        //  1. LISTA DE NO ENCONTRADOS
        // =========================================
        public ActionResult Index()
        {
            var repo = new ReviewRepository();
            var data = repo.GetAll();

            return View(data);
        }

        // =========================================
        //  2. ELIMINAR DE REVIEW
        // =========================================
        [HttpPost]
        public ActionResult Delete(int fcc)
        {
            var repo = new ReviewRepository();

            repo.Delete(fcc);

            //   modal de éxito
            TempData["Success"] = "ok";

            return RedirectToAction("Index");
        }

        // =========================================
        //  3. RECIBE REGISTROS DESDE HOME (PENDING)
        // =========================================
        [HttpPost]
        public ActionResult Add(ReviewItem item)
        {
            var repo = new ReviewRepository();

            //  evitar duplicados (recomendación)
            var existing = repo.GetAll().Any(x => x.fcc == item.fcc);

            if (!existing)
            {
                repo.Insert(item);
            }

            TempData["Success"] = "ok";

            // vuelve a Home (porque viene de Pending)
            return RedirectToAction("Index", "Home");
        }

  


    }
}

