using System;
using System.Linq;
using System.Web.Http;
using Impulsa_ComayaguaP.Models;
using Impulsa_ComayaguaP.Security;

namespace Impulsa_ComayaguaP.Controllers
{
    public class LoginDto
    {
        public string CorreoElectronico { get; set; }
        public string Password { get; set; }
    }

    [AllowAnonymous]
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        /// <summary>Registra una credencial nueva con rol "Usuario".</summary>
        [HttpPost, Route("registro")]
        public IHttpActionResult Registro(LoginDto dto)
        {
            if (dto == null
                || string.IsNullOrWhiteSpace(dto.CorreoElectronico)
                || string.IsNullOrWhiteSpace(dto.Password)
                || dto.Password.Length < 8)
            {
                return BadRequest("Correo requerido y contraseña de al menos 8 caracteres.");
            }

            var correo = dto.CorreoElectronico.Trim().ToLower();

            if (db.Credenciales.Any(c => c.CorreoElectronico == correo))
            {
                return BadRequest("Ese correo ya está registrado.");
            }

            var salt = PasswordHasher.GenerarSalt();
            db.Credenciales.Add(new Credencial
            {
                CorreoElectronico = correo,
                Salt = salt,
                PasswordHash = PasswordHasher.Hash(dto.Password, salt),
                Rol = "Usuario"
            });
            db.SaveChanges();

            return Ok(new { mensaje = "Usuario registrado correctamente." });
        }

        /// <summary>Valida las credenciales y devuelve un token JWT.</summary>
        [HttpPost, Route("login")]
        public IHttpActionResult Login(LoginDto dto)
        {
            if (dto == null
                || string.IsNullOrWhiteSpace(dto.CorreoElectronico)
                || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest("Correo y contraseña son requeridos.");
            }

            var correo = dto.CorreoElectronico.Trim().ToLower();
            var cred = db.Credenciales.FirstOrDefault(c => c.CorreoElectronico == correo);

            if (cred == null || !PasswordHasher.Verificar(dto.Password, cred.Salt, cred.PasswordHash))
            {
                return Unauthorized();
            }

            DateTime expira;
            var token = JwtHelper.GenerarToken(cred, out expira);

            return Ok(new { token = token, tipo = "Bearer", expira = expira, rol = cred.Rol });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
