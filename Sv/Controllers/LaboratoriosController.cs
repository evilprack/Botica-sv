using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class LaboratoriosController : Controller
    {
        private readonly AdoHelper _db;
        public LaboratoriosController(AdoHelper db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var labs = _db.GetLaboratorios();
            return View(labs);
        }

        public IActionResult List()
        {
            var labs = _db.GetLaboratorios();
            return PartialView("_LaboratoriosList", labs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Laboratorio l)
        {
            if (ModelState.IsValid)
            {
                _db.InsertarLaboratorio(l);
                return RedirectToAction("Index");
            }
            return View(l);
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var l = _db.GetLaboratorioPorId(id);
            if (l == null) return NotFound();
            return View(l);
        }

        [HttpPost]
        public IActionResult Edit(Laboratorio l)
        {
            if (ModelState.IsValid)
            {
                _db.ActualizarLaboratorio(l);
                return RedirectToAction("Index");
            }
            return View(l);
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            _db.EliminarLaboratorio(id);
            return RedirectToAction("Index");
        }

        public IActionResult Inactivos()
        {
            var list = _db.GetLaboratoriosInactivos();
            return View(list);
        }

        [HttpPost]
        public IActionResult Reactivar(string id)
        {
            _db.ReactivarLaboratorio(id);
            return RedirectToAction("Inactivos");
        }
    }
}
