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
    public class CampanasController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/Campañas
        public IQueryable<Campana> GetCampaña()
        {
            return db.Campaña;
        }

        // GET: api/Campañas/5
        [ResponseType(typeof(Campana))]
        public IHttpActionResult GetCampaña(int id)
        {
            Campana campaña = db.Campaña.Find(id);
            if (campaña == null)
            {
                return NotFound();
            }

            return Ok(campaña);
        }

        // PUT: api/Campañas/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutCampaña(int id, Campana campaña)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != campaña.Id)
            {
                return BadRequest();
            }

            db.Entry(campaña).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CampañaExists(id))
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

        // POST: api/Campañas
        [ResponseType(typeof(Campana))]
        public IHttpActionResult PostCampaña(Campana campaña)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Campaña.Add(campaña);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = campaña.Id }, campaña);
        }

        // DELETE: api/Campañas/5
        [ResponseType(typeof(Campana))]
        public IHttpActionResult DeleteCampaña(int id)
        {
            Campana campaña = db.Campaña.Find(id);
            if (campaña == null)
            {
                return NotFound();
            }

            db.Campaña.Remove(campaña);
            db.SaveChanges();

            return Ok(campaña);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool CampañaExists(int id)
        {
            return db.Campaña.Count(e => e.Id == id) > 0;
        }
    }
}