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
    public class BeneficiariosController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();


        // GET: api/Beneficiarios
        /// <summary>
        /// Muestra todos los beneficiarios.
        /// </summary>
        /// <returns></returns>
        public IQueryable<Beneficiario> GetBeneficiarios()
        {
            return db.Beneficiarios;
        }

        // GET: api/Beneficiarios/5
        /// <summary>
        /// Muestra un beneficiario en específico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(Beneficiario))]
        public IHttpActionResult GetBeneficiario(int id)
        {
            Beneficiario beneficiario = db.Beneficiarios.Find(id);
            if (beneficiario == null)
            {
                return NotFound();
            }

            return Ok(beneficiario);
        }

        // PUT: api/Beneficiarios/5
        /// <summary>
        /// Actualiza un beneficiario existente.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="beneficiario"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutBeneficiario(int id, Beneficiario beneficiario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != beneficiario.Id)
            {
                return BadRequest();
            }

            db.Entry(beneficiario).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BeneficiarioExists(id))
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

        // POST: api/Beneficiarios
        /// <summary>
        /// Añade un nuevo beneficiario.
        /// </summary>
        /// <param name="beneficiario"></param>
        /// <returns></returns>
        [ResponseType(typeof(Beneficiario))]
        public IHttpActionResult PostBeneficiario(Beneficiario beneficiario)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Beneficiarios.Add(beneficiario);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = beneficiario.Id }, beneficiario);
        }

        // DELETE: api/Beneficiarios/5
        /// <summary>
        /// Eliminia un beneficiario de la lista.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(Beneficiario))]
        public IHttpActionResult DeleteBeneficiario(int id)
        {
            Beneficiario beneficiario = db.Beneficiarios.Find(id);
            if (beneficiario == null)
            {
                return NotFound();
            }

            db.Beneficiarios.Remove(beneficiario);
            db.SaveChanges();

            return Ok(beneficiario);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool BeneficiarioExists(int id)
        {
            return db.Beneficiarios.Count(e => e.Id == id) > 0;
        }
    }
}