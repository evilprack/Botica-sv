using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AdoHelper _db;
        public UsuariosController(AdoHelper db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var usuarios = _db.GetUsuarios();
            return View(usuarios);
        }

        public IActionResult List()
        {
            var usuarios = _db.GetUsuarios();
            return PartialView("_UsuariosList", usuarios);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = new SelectList(_db.GetRoles(), "IdRol", "NombreRol");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Usuario u)
        {
            if (ModelState.IsValid)
            {
                _db.InsertarUsuario(u);
                return RedirectToAction("Index");
            }
            ViewBag.Roles = new SelectList(_db.GetRoles(), "IdRol", "NombreRol");
            return View(u);
        }

        [HttpGet]
        public IActionResult Edit(string id)
        {
            var u = _db.GetUsuarioPorId(id);
            if (u == null) return NotFound();
            ViewBag.Roles = new SelectList(_db.GetRoles(), "IdRol", "NombreRol", u.IdRol);
            return View(u);
        }

        [HttpPost]
        public IActionResult Edit(Usuario u)
        {
            if (ModelState.IsValid)
            {
                _db.ActualizarUsuario(u);
                return RedirectToAction("Index");
            }
            ViewBag.Roles = new SelectList(_db.GetRoles(), "IdRol", "NombreRol", u.IdRol);
            return View(u);
        }

        [HttpPost]
        public IActionResult Delete(string id)
        {
            _db.EliminarUsuario(id);
            return RedirectToAction("Index");
        }

        public IActionResult Inactivos()
        {
            var list = _db.GetUsuariosInactivos();
            return View(list);
        }

        [HttpPost]
        public IActionResult Reactivar(string id)
        {
            _db.ReactivarUsuario(id);
            return RedirectToAction("Inactivos");
        }
    }
}
