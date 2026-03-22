using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using practica.Data;
using practica.Models;

namespace practica.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int MAX_INTENTOS = 3;
        private const int MINUTOS_BLOQUEO = 5;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? mensaje = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Perfil");
            }

            if (mensaje == "sesion_expirada")
            {
                ViewBag.MensajeInfo = "Su sesión ha expirado debido a inactividad. Por favor, inicie sesión nuevamente.";
            }
            else if (mensaje == "logout")
            {
                ViewBag.MensajeInfo = "Ha cerrado sesión correctamente.";
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Buscar usuario
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == model.NombreUsuario);

            if (usuario == null)
            {
                ViewBag.MensajeError = "El usuario ingresado no existe en el sistema.";
                return View(model);
            }

            // Verificar bloqueo
            if (usuario.EstaBloqueado)
            {
                var minutos = (int)Math.Ceiling((usuario.BloqueadoHasta!.Value - DateTime.Now).TotalMinutes);
                ViewBag.MensajeError = $"Su cuenta se encuentra bloqueada temporalmente. Intente nuevamente en {minutos} minuto(s).";
                return View(model);
            }

            // Verificar activo
            if (!usuario.Activo)
            {
                ViewBag.MensajeError = "Su cuenta se encuentra desactivada. Contacte al administrador.";
                return View(model);
            }

            // Validar contraseña
            if (usuario.Contrasena != model.Contrasena)
            {
                usuario.IntentosLogin++;

                if (usuario.IntentosLogin >= MAX_INTENTOS)
                {
                    usuario.BloqueadoHasta = DateTime.Now.AddMinutes(MINUTOS_BLOQUEO);
                    usuario.IntentosLogin = 0;
                    await _context.SaveChangesAsync();
                    ViewBag.MensajeError = $"Ha excedido el número máximo de intentos ({MAX_INTENTOS}). Su cuenta ha sido bloqueada por {MINUTOS_BLOQUEO} minutos.";
                    return View(model);
                }

                await _context.SaveChangesAsync();
                var restantes = MAX_INTENTOS - usuario.IntentosLogin;
                ViewBag.MensajeError = $"Credenciales incorrectas. Le quedan {restantes} intento(s) antes del bloqueo.";
                return View(model);
            }

            // Login bien
            usuario.IntentosLogin = 0;
            usuario.BloqueadoHasta = null;
            usuario.UltimoAcceso = DateTime.Now;
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim("NombreCompleto", usuario.NombreCompleto),
                new Claim("Cargo", usuario.Cargo ?? ""),
                new Claim("Dependencia", usuario.Dependencia ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(2)
                });

            return RedirectToAction("Index", "Perfil");
        }

        public async Task<IActionResult> Logout(string? reason = null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (reason == "expired")
            {
                return RedirectToAction("Login", new { mensaje = "sesion_expirada" });
            }

            return RedirectToAction("Login", new { mensaje = "logout" });
        }
    }
}
