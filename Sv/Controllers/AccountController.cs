using Microsoft.AspNetCore.Mvc;
using wbds.Helpers;
using wbds.Models;

namespace wbds.Controllers
{
    public class AccountController : Controller
    {
        private readonly AdoHelper _db;

        public AccountController(AdoHelper db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string NomU, string PassU)
        {
            var usuario = _db.ValidateUser(NomU, PassU);
            if (usuario != null)
            {
                // Guardar datos simples en sesión para este ejemplo
                HttpContext.Session.SetString("CodU", usuario.CodU);
                HttpContext.Session.SetString("NomU", usuario.NomU);
                HttpContext.Session.SetInt32("IdRol", usuario.IdRol);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
