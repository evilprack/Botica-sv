using Microsoft.AspNetCore.Mvc;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class RolesController : Controller
    {
        private readonly AdoHelper _db;
        public RolesController(AdoHelper db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var roles = _db.GetRoles();
            return View(roles);
        }

        public IActionResult List()
        {
            var roles = _db.GetRoles();
            return PartialView("_RolesList", roles);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Rol r)
        {
            if (ModelState.IsValid)
            {
                _db.InsertarRol(r);
                return RedirectToAction("Index");
            }
            return View(r);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var rol = _db.GetRoles().Find(x => x.IdRol == id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost]
        public IActionResult Edit(Rol r)
        {
            if (ModelState.IsValid)
            {
                _db.ActualizarRol(r);
                return RedirectToAction("Index");
            }
            return View(r);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _db.EliminarRol(id);
            return RedirectToAction("Index");
        }

        public IActionResult Inactivos()
        {
            // The Rol table in the provided DB doesn't include an Estado column.
            // There's no concept of inactive roles in the current schema.
            // Return an empty view informing the user.
            return View();
        }
    }
}
