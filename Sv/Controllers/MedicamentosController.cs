using Microsoft.AspNetCore.Mvc;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class MedicamentosController : Controller
    {
        private readonly AdoHelper _db;
        public MedicamentosController(AdoHelper db)
        {
            _db = db;
        }

            public IActionResult Index()
        {
            var lista = _db.GetMedicamentos();
            return View(lista);
        }

        public IActionResult List()
        {
            var lista = _db.GetMedicamentos();
            return PartialView("_MedicamentosList", lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Medicamento m)
        {
            if (ModelState.IsValid)
            {
                _db.InsertarMedicamento(m);
                return RedirectToAction("Index");
            }
            return View(m);
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var m = _db.GetMedicamentoPorId(id);
            if (m == null) return NotFound();
            return View(m);
        }

        [HttpPost]
        public IActionResult Edit(Medicamento m)
        {
            if (ModelState.IsValid)
            {
                _db.ActualizarMedicamento(m);
                return RedirectToAction("Index");
            }
            return View(m);
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            _db.EliminarMedicamento(id);
            return RedirectToAction("Index");
        }

        public IActionResult Inactivos()
        {
            var list = _db.GetMedicamentosInactivos();
            return View(list);
        }

        [HttpPost]
        public IActionResult Reactivar(string id)
        {
            _db.ReactivarMedicamento(id);
            return RedirectToAction("Inactivos");
        }
    }
}
