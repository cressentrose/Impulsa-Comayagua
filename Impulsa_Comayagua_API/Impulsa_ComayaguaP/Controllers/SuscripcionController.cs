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
    public class SuscripcionController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/Suscripcion
        public IQueryable<Suscripcion> GetSuscripcion()
        {
            return db.Suscripcion;
        }

        // GET: api/Suscripcion/5
        [ResponseType(typeof(Suscripcion))]
        public IHttpActionResult GetSuscripcion(int id)
        {
            Suscripcion suscripcion = db.Suscripcion.Find(id);
            if (suscripcion == null)
            {
                return NotFound();
            }

            return Ok(suscripcion);
        }

        // PUT: api/Suscripcion/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutSuscripcion(int id, Suscripcion suscripcion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != suscripcion.Id)
            {
                return BadRequest();
            }

            db.Entry(suscripcion).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SuscripcionExists(id))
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

        // POST: api/Suscripcion
        [ResponseType(typeof(Suscripcion))]
        public IHttpActionResult PostSuscripcion(Suscripcion suscripcion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Suscripcion.Add(suscripcion);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = suscripcion.Id }, suscripcion);
        }

        // DELETE: api/Suscripcion/5
        [ResponseType(typeof(Suscripcion))]
        public IHttpActionResult DeleteSuscripcion(int id)
        {
            Suscripcion suscripcion = db.Suscripcion.Find(id);
            if (suscripcion == null)
            {
                return NotFound();
            }

            db.Suscripcion.Remove(suscripcion);
            db.SaveChanges();

            return Ok(suscripcion);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool SuscripcionExists(int id)
        {
            return db.Suscripcion.Count(e => e.Id == id) > 0;
        }
    }
}