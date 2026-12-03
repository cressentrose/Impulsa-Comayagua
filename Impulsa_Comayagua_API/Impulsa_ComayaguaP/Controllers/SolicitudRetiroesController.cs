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
    public class SolicitudRetiroesController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/SolicitudRetiroes
        /// <summary>
        /// Muestra todas las solicitudes de retiro de una campaña.
        /// </summary>
        /// <returns></returns>
        public IQueryable<SolicitudRetiro> GetSolicitudRetiroes()
        {
            return db.SolicitudRetiro;
        }

        // GET: api/SolicitudRetiroes/5
        /// <summary>
        /// Muestra una solicitud de retiro en especifico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(SolicitudRetiro))]
        public IHttpActionResult GetSolicitudRetiro(int id)
        {
            SolicitudRetiro solicitudRetiro = db.SolicitudRetiro.Find(id);
            if (solicitudRetiro == null)
            {
                return NotFound();
            }

            return Ok(solicitudRetiro);
        }

        // PUT: api/SolicitudRetiroes/5
        /// <summary>
        /// Actualiza una solicitud de retiro.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="solicitudRetiro"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutSolicitudRetiro(int id, SolicitudRetiro solicitudRetiro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != solicitudRetiro.Id)
            {
                return BadRequest();
            }

            db.Entry(solicitudRetiro).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitudRetiroExists(id))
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

        // POST: api/SolicitudRetiroes
        /// <summary>
        /// Añade una solicitud de retiro.
        /// </summary>
        /// <param name="solicitudRetiro"></param>
        /// <returns></returns>
        [ResponseType(typeof(SolicitudRetiro))]
        public IHttpActionResult PostSolicitudRetiro(SolicitudRetiro solicitudRetiro)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.SolicitudRetiro.Add(solicitudRetiro);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = solicitudRetiro.Id }, solicitudRetiro);
        }

        // DELETE: api/SolicitudRetiroes/5
        /// <summary>
        /// Elimina una solicitud de retiro.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(SolicitudRetiro))]
        public IHttpActionResult DeleteSolicitudRetiro(int id)
        {
            SolicitudRetiro solicitudRetiro = db.SolicitudRetiro.Find(id);
            if (solicitudRetiro == null)
            {
                return NotFound();
            }

            db.SolicitudRetiro.Remove(solicitudRetiro);
            db.SaveChanges();

            return Ok(solicitudRetiro);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool SolicitudRetiroExists(int id)
        {
            return db.SolicitudRetiro.Count(e => e.Id == id) > 0;
        }
    }
}