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
    public class FlexibleModeloController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/FlexibleModelo
        public IQueryable<FlexibleModelo> GetModeloFinanciacion()
        {
            return db.ModeloFinanciacion.OfType<FlexibleModelo>();
        }


        // PUT: api/FlexibleModelo/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutFlexibleModelo(int id, FlexibleModelo flexibleModelo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != flexibleModelo.Id)
            {
                return BadRequest();
            }
            var modeloExistente = db.ModeloFinanciacion.OfType<FlexibleModelo>().FirstOrDefault(m => m.Id == id);

            if (modeloExistente == null)
            {
                return NotFound();
            }

            try
            {
                db.Entry(modeloExistente).CurrentValues.SetValues(flexibleModelo);
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlexibleModeloExists(id))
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

        // POST: api/FlexibleModelo
        [ResponseType(typeof(FlexibleModelo))]
        public IHttpActionResult PostFlexibleModelo(FlexibleModelo flexibleModelo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                db.ModeloFinanciacion.Add(flexibleModelo);
                db.SaveChanges();
                return CreatedAtRoute("DefaultApi", new { id = flexibleModelo.Id }, flexibleModelo);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/FlexibleModelo/5
        [ResponseType(typeof(FlexibleModelo))]
        public IHttpActionResult DeleteFlexibleModelo(int id)
        {
            FlexibleModelo flexibleModelo = db.ModeloFinanciacion
                                              .OfType<FlexibleModelo>()
                                              .FirstOrDefault(m => m.Id == id);

            if (flexibleModelo == null)
            {
                return NotFound();
            }

            db.ModeloFinanciacion.Remove(flexibleModelo);
            db.SaveChanges();

            return Ok(flexibleModelo);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool FlexibleModeloExists(int id)
        {
            return db.ModeloFinanciacion.Count(e => e.Id == id) > 0;
        }
    }
}