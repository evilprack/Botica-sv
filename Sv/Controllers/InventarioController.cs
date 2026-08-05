using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class InventarioController : Controller
    {
        private readonly AdoHelper _db;
        public InventarioController(AdoHelper db)
        {
            _db = db;
        }

            public IActionResult Index()
        {
            var lista = _db.GetDetalleMedicamentos();
            return View(lista);
        }

        public IActionResult List()
        {
            var lista = _db.GetDetalleMedicamentos();
            return PartialView("_InventarioList", lista);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Medicamentos = new SelectList(_db.GetMedicamentos(), "CODM", "DESM");
            ViewBag.Presentaciones = new SelectList(_db.GetPresentaciones(), "CODP", "DESP");
            ViewBag.Laboratorios = new SelectList(_db.GetLaboratorios(), "CODL", "NOML");
            ViewBag.Usuarios = new SelectList(_db.GetUsuarios(), "CodU", "NomU");
            return View();
        }

        [HttpPost]
        public IActionResult Create(DetalleMedicamento d)
        {
            if (ModelState.IsValid)
            {
                _db.InsertarDetalle(d);
                return RedirectToAction("Index");
            }
            ViewBag.Medicamentos = new SelectList(_db.GetMedicamentos(), "CODM", "DESM");
            ViewBag.Presentaciones = new SelectList(_db.GetPresentaciones(), "CODP", "DESP");
            ViewBag.Laboratorios = new SelectList(_db.GetLaboratorios(), "CODL", "NOML");
            ViewBag.Usuarios = new SelectList(_db.GetUsuarios(), "CodU", "NomU");
            return View(d);
        }

        [HttpGet]
        public IActionResult Edit(long id)
        {
            var d = _db.GetDetallePorId(id);
            if (d == null) return NotFound();
            ViewBag.Medicamentos = new SelectList(_db.GetMedicamentos(), "CODM", "DESM", d.CODM);
            ViewBag.Presentaciones = new SelectList(_db.GetPresentaciones(), "CODP", "DESP", d.CODP);
            ViewBag.Laboratorios = new SelectList(_db.GetLaboratorios(), "CODL", "NOML", d.CODL);
            ViewBag.Usuarios = new SelectList(_db.GetUsuarios(), "CodU", "NomU", d.CodU);
            return View(d);
        }

        [HttpPost]
        public IActionResult Edit(DetalleMedicamento d)
        {
            if (ModelState.IsValid)
            {
                _db.ActualizarDetalle(d);
                return RedirectToAction("Index");
            }
            ViewBag.Medicamentos = new SelectList(_db.GetMedicamentos(), "CODM", "DESM", d.CODM);
            ViewBag.Presentaciones = new SelectList(_db.GetPresentaciones(), "CODP", "DESP", d.CODP);
            ViewBag.Laboratorios = new SelectList(_db.GetLaboratorios(), "CODL", "NOML", d.CODL);
            ViewBag.Usuarios = new SelectList(_db.GetUsuarios(), "CodU", "NomU", d.CodU);
            return View(d);
        }

        [HttpPost]
        public IActionResult Delete(long id)
        {
            _db.EliminarDetalle(id);
            return RedirectToAction("Index");
        }

        public IActionResult Inactivos()
        {
            var list = _db.GetDetalleInactivos();
            return View(list);
        }

        [HttpPost]
        public IActionResult Reactivar(long id)
        {
            _db.ReactivarDetalle(id);
            return RedirectToAction("Inactivos");
        }
    }
}
