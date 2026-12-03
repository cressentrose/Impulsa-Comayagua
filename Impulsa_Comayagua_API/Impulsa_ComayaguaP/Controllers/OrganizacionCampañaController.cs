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
    public class OrganizacionCampañaController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/OrganizacionCampaña
        /// <summary>
        /// Muestra todas las Organizaciones que han creado una campaña.
        /// </summary>
        /// <returns></returns>
        public IQueryable<OrganizacionCampana> GetOrganizacionCampaña()
        {
            return db.OrganizacionCampaña;
        }

        // GET: api/OrganizacionCampaña/5
        /// <summary>
        /// Muestra la información de una campaña con Organización en específico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(OrganizacionCampana))]
        public IHttpActionResult GetOrganizacionCampaña(int id)
        {
            OrganizacionCampana organizacionCampaña = db.OrganizacionCampaña.Find(id);
            if (organizacionCampaña == null)
            {
                return NotFound();
            }

            return Ok(organizacionCampaña);
        }

        // PUT: api/OrganizacionCampaña/5
        /// <summary>
        /// Actualiza la información de una campaña con Organización.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="organizacionCampaña"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutOrganizacionCampaña(int id, OrganizacionCampana organizacionCampaña)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != organizacionCampaña.Id)
            {
                return BadRequest();
            }

            db.Entry(organizacionCampaña).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrganizacionCampañaExists(id))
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

        // POST: api/OrganizacionCampaña
        /// <summary>
        /// Añade una nueva campaña con Organización.
        /// </summary>
        /// <param name="organizacionCampaña"></param>
        /// <returns></returns>
        [ResponseType(typeof(OrganizacionCampana))]
        public IHttpActionResult PostOrganizacionCampaña(OrganizacionCampana organizacionCampaña)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.OrganizacionCampaña.Add(organizacionCampaña);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = organizacionCampaña.Id }, organizacionCampaña);
        }

        // DELETE: api/OrganizacionCampaña/5
        /// <summary>
        /// Elimina una campaña.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(OrganizacionCampana))]
        public IHttpActionResult DeleteOrganizacionCampaña(int id)
        {
            OrganizacionCampana organizacionCampaña = db.OrganizacionCampaña.Find(id);
            if (organizacionCampaña == null)
            {
                return NotFound();
            }

            db.OrganizacionCampaña.Remove(organizacionCampaña);
            db.SaveChanges();

            return Ok(organizacionCampaña);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool OrganizacionCampañaExists(int id)
        {
            return db.OrganizacionCampaña.Count(e => e.Id == id) > 0;
        }
    }
}