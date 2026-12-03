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
    public class OrganizacionsController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/Organizacions
        /// <summary>
        /// Muestra todas las organizaciones registradas.
        /// </summary>
        /// <returns></returns>
        public IQueryable<Organizacion> GetOrganizacions()
        {
            return db.Organizacion;
        }

        // GET: api/Organizacions/5
        /// <summary>
        /// Muestra una Organización en específico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(Organizacion))]
        public IHttpActionResult GetOrganizacion(int id)
        {
            Organizacion organizacion = db.Organizacion.Find(id);
            if (organizacion == null)
            {
                return NotFound();
            }

            return Ok(organizacion);
        }

        // PUT: api/Organizacions/5
        /// <summary>
        /// Actualiza una Organización existente.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="organizacion"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutOrganizacion(int id, Organizacion organizacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != organizacion.OrgId)
            {
                return BadRequest();
            }

            db.Entry(organizacion).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrganizacionExists(id))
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

        // POST: api/Organizacions
        /// <summary>
        /// Añade una nueva organización.
        /// </summary>
        /// <param name="organizacion"></param>
        /// <returns></returns>
        [ResponseType(typeof(Organizacion))]
        public IHttpActionResult PostOrganizacion(Organizacion organizacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Organizacion.Add(organizacion);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = organizacion.OrgId }, organizacion);
        }

        // DELETE: api/Organizacions/5
        /// <summary>
        /// Elimina una Organización.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(Organizacion))]
        public IHttpActionResult DeleteOrganizacion(int id)
        {
            Organizacion organizacion = db.Organizacion.Find(id);
            if (organizacion == null)   
            {
                return NotFound();
            }

            db.Organizacion.Remove(organizacion);
            db.SaveChanges();

            return Ok(organizacion);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool OrganizacionExists(int id)
        {
            return db.Organizacion.Count(e => e.OrgId == id) > 0;
        }
    }
}