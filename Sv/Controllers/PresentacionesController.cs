using Microsoft.AspNetCore.Mvc;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class PresentacionesController : Controller
    {
        private readonly AdoHelper _db;
        public PresentacionesController(AdoHelper db)
        {
            _db = db;
        }

            public IActionResult Index()
        {
            var lista = _db.GetPresentaciones();
            return View(lista);
        }

        public IActionResult List()
        {
            var lista = _db.GetPresentaciones();
            return PartialView("_PresentacionesList", lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Presentacion p)
        {
            if (ModelState.IsValid)
            {
                _db.InsertarPresentacion(p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var p = _db.GetPresentacionPorId(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        public IActionResult Edit(Presentacion p)
        {
            if (ModelState.IsValid)
            {
                _db.ActualizarPresentacion(p);
                return RedirectToAction("Index");
            }
            return View(p);
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            _db.EliminarPresentacion(id);
            return RedirectToAction("Index");
        }

        public IActionResult Inactivos()
        {
            var list = _db.GetPresentacionesInactivos();
            return View(list);
        }

        [HttpPost]
        public IActionResult Reactivar(string id)
        {
            _db.ReactivarPresentacion(id);
            return RedirectToAction("Inactivos");
        }
    }
}
