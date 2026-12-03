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
    public class ModeloFinanciacionController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/ModeloFinanciacion
        public IQueryable<ModeloFinanciacion> GetModeloFinanciacion()
        {
            return db.ModeloFinanciacion;
        }

        // GET: api/ModeloFinanciacion/5
        [ResponseType(typeof(ModeloFinanciacion))]
        public IHttpActionResult GetModeloFinanciacion(int id)
        {
            ModeloFinanciacion modeloFinanciacion = db.ModeloFinanciacion.Find(id);
            if (modeloFinanciacion == null)
            {
                return NotFound();
            }

            return Ok(modeloFinanciacion);
        }

        // PUT: api/ModeloFinanciacion/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutModeloFinanciacion(int id, ModeloFinanciacion modeloFinanciacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != modeloFinanciacion.Id)
            {
                return BadRequest();
            }

            db.Entry(modeloFinanciacion).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ModeloFinanciacionExists(id))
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

        // POST: api/ModeloFinanciacion
        [ResponseType(typeof(ModeloFinanciacion))]
        public IHttpActionResult PostModeloFinanciacion(ModeloFinanciacion modeloFinanciacion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.ModeloFinanciacion.Add(modeloFinanciacion);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = modeloFinanciacion.Id }, modeloFinanciacion);
        }

        // DELETE: api/ModeloFinanciacion/5
        [ResponseType(typeof(ModeloFinanciacion))]
        public IHttpActionResult DeleteModeloFinanciacion(int id)
        {
            ModeloFinanciacion modeloFinanciacion = db.ModeloFinanciacion.Find(id);
            if (modeloFinanciacion == null)
            {
                return NotFound();
            }

            db.ModeloFinanciacion.Remove(modeloFinanciacion);
            db.SaveChanges();

            return Ok(modeloFinanciacion);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool ModeloFinanciacionExists(int id)
        {
            return db.ModeloFinanciacion.Count(e => e.Id == id) > 0;
        }
    }
}