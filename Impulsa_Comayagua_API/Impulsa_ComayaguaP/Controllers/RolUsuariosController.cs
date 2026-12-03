using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using Impulsa_ComayaguaP.Models;

namespace Impulsa_ComayaguaP.Controllers
{
    public class RolUsuariosController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/RolUsuarios
        /// <summary>
        /// Muestra todos los roles de usuarios registrados.
        /// </summary>
        /// <returns></returns>
        public IQueryable<RolUsuario> GetRolUsuarios()
        {
            return db.RolUsuario;
        }

        // GET: api/RolUsuarios/5
        /// <summary>
        /// Muestra un rol de usuario en especifico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(RolUsuario))]
        public IHttpActionResult GetRolUsuario(int id)
        {
            RolUsuario rolUsuario = db.RolUsuario.Find(id);
            if (rolUsuario == null)
            {
                return NotFound();
            }

            return Ok(rolUsuario);
        }

        // PUT: api/RolUsuarios/5
        /// <summary>
        /// Actualiza un rol de usuario.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rolUsuario"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutRolUsuario(int id, RolUsuario rolUsuario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != rolUsuario.UsuarioId)
            {
                return BadRequest();
            }

            db.Entry(rolUsuario).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RolUsuarioExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/RolUsuarios
        /// <summary>
        /// Añade un nuevo rol de usuario.
        /// </summary>
        /// <param name="rolUsuario"></param>
        /// <returns></returns>
        [ResponseType(typeof(RolUsuario))]
        public IHttpActionResult PostRolUsuario(RolUsuario rolUsuario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.RolUsuario.Add(rolUsuario);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = rolUsuario.UsuarioId }, rolUsuario);
        }

        // DELETE: api/RolUsuarios/5
        /// <summary>
        /// Elimina un rol de usuario.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(RolUsuario))]
        public IHttpActionResult DeleteRolUsuario(int id)
        {
            RolUsuario rolUsuario = db.RolUsuario.Find(id);
            if (rolUsuario == null)
            {
                return NotFound();
            }

            db.RolUsuario.Remove(rolUsuario);
            db.SaveChanges();

            return Ok(rolUsuario);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool RolUsuarioExists(int id)
        {
            return db.RolUsuario.Count(e => e.UsuarioId == id) > 0;
        }
    }
}