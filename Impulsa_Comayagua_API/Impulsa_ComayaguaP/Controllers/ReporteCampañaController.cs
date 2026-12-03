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
    public class ReporteCampanaController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/ReporteCampaña
        /// <summary>
        /// Muestra todos los reportes de campañas registrados.
        /// </summary>
        /// <returns></returns>
        public IQueryable<ReporteCampana> GetReporteCampaña()
        {
            return db.ReporteCampaña;
        }

        // GET: api/ReporteCampaña/5
        /// <summary>
        /// Muestra el reporte de una campaña en especifico.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(ReporteCampana))]
        public IHttpActionResult GetReporteCampaña(int id)
        {
            ReporteCampana reporteCampaña = db.ReporteCampaña.Find(id);
            if (reporteCampaña == null)
            {
                return NotFound();
            }

            return Ok(reporteCampaña);
        }

        // PUT: api/ReporteCampaña/5
        /// <summary>
        /// Actualiza la información de un reporte de campaña existente.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="reporteCampaña"></param>
        /// <returns></returns>
        [ResponseType(typeof(void))]
        public IHttpActionResult PutReporteCampaña(int id, ReporteCampana reporteCampaña)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != reporteCampaña.Id)
            {
                return BadRequest();
            }

            db.Entry(reporteCampaña).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReporteCampañaExists(id))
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

        // POST: api/ReporteCampaña
        /// <summary>
        /// Añade un nuevo reporte de campaña.
        /// </summary>
        /// <param name="reporteCampaña"></param>
        /// <returns></returns>
        [ResponseType(typeof(ReporteCampana))]
        public IHttpActionResult PostReporteCampaña(ReporteCampana reporteCampaña)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.ReporteCampaña.Add(reporteCampaña);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = reporteCampaña.Id }, reporteCampaña);
        }

        // DELETE: api/ReporteCampaña/5
        /// <summary>
        /// Elimina un reporte de campaña.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ResponseType(typeof(ReporteCampana))]
        public IHttpActionResult DeleteReporteCampaña(int id)
        {
            ReporteCampana reporteCampaña = db.ReporteCampaña.Find(id);
            if (reporteCampaña == null)
            {
                return NotFound();
            }

            db.ReporteCampaña.Remove(reporteCampaña);
            db.SaveChanges();

            return Ok(reporteCampaña);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool ReporteCampañaExists(int id)
        {
            return db.ReporteCampaña.Count(e => e.Id == id) > 0;
        }
    }
}