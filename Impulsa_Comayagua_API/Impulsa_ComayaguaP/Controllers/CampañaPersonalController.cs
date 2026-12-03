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
    public class CampanaPersonalController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/CampañaPersonal
        public IQueryable<CampanaPersonal> GetCampañaPersonal()
        {
            return db.CampañaPersonal;
        }

        //

        // GET: api/CampañaPersonal/5
        [ResponseType(typeof(CampanaPersonal))]
        public IHttpActionResult GetCampañaPersonal(int id)
        {
            CampanaPersonal campañaPersonal = db.CampañaPersonal.Find(id);
            if (campañaPersonal == null)
            {
                return NotFound();
            }

            return Ok(campañaPersonal);
        }

        // PUT: api/CampañaPersonal/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutCampañaPersonal(int id, CampanaPersonal campañaPersonal)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != campañaPersonal.Id)
            {
                return BadRequest();
            }

            db.Entry(campañaPersonal).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CampañaPersonalExists(id))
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

        // POST: api/CampañaPersonal
        [ResponseType(typeof(CampanaPersonal))]
        public IHttpActionResult PostCampañaPersonal(CampanaPersonal campañaPersonal)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.CampañaPersonal.Add(campañaPersonal);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = campañaPersonal.Id }, campañaPersonal);
        }

        // DELETE: api/CampañaPersonal/5
        [ResponseType(typeof(CampanaPersonal))]
        public IHttpActionResult DeleteCampañaPersonal(int id)
        {
            CampanaPersonal campañaPersonal = db.CampañaPersonal.Find(id);
            if (campañaPersonal == null)
            {
                return NotFound();
            }

            db.CampañaPersonal.Remove(campañaPersonal);
            db.SaveChanges();

            return Ok(campañaPersonal);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool CampañaPersonalExists(int id)
        {
            return db.CampañaPersonal.Count(e => e.Id == id) > 0;
        }
    }
}