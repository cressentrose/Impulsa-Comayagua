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
    public class DonacionsController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/Donacions
        /// <summary>
        /// Muestra todas las donaciones realizadas.
        /// </summary>
        /// <returns></returns>
        public IQueryable<Donacion> GetDonacions()
        {
            return db.Donacion;
        }

        // GET: api/Donacions/5
        /// <summary>
        /// Muestra una donación en específico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(Donacion))]
        public IHttpActionResult GetDonacion(double id)
        {
            Donacion donacion = db.Donacion.Find(id);
            if (donacion == null)
            {
                return NotFound();
            }

            return Ok(donacion);
        }

        // PUT: api/Donacions/5
        /// <summary>
        /// Actualiza la información de una donación.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="donacion"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutDonacion(double id, Donacion donacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != donacion.Monto)
            {
                return BadRequest();
            }

            db.Entry(donacion).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DonacionExists(id))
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

        // POST: api/Donacions
        /// <summary>
        /// Añade una nueva donación.
        /// </summary>
        /// <param name="donacion"></param>
        /// <returns></returns>
        [ResponseType(typeof(Donacion))]
        public IHttpActionResult PostDonacion(Donacion donacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Donacion.Add(donacion);

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                if (DonacionExists(donacion.Monto))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtRoute("DefaultApi", new { id = donacion.Monto }, donacion);
        }

        // DELETE: api/Donacions/5
        /// <summary>
        /// Elimina una donación realizada.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(Donacion))]
        public IHttpActionResult DeleteDonacion(double id)
        {
            Donacion donacion = db.Donacion.Find(id);
            if (donacion == null)
            {
                return NotFound();
            }

            db.Donacion.Remove(donacion);
            db.SaveChanges();

            return Ok(donacion);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool DonacionExists(double id)
        {
            return db.Donacion.Count(e => e.Monto == id) > 0;
        }
    }
}