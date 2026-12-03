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
    public class TodoNadaModeloFController : ApiController
    {
        private DbContextImpulsa_ComayaguaP db = new DbContextImpulsa_ComayaguaP();

        // GET: api/TodoNadaModeloF
        public IQueryable<TodoNadaModeloF> GetModeloFinanciacion()
        {
            return db.ModeloFinanciacion.OfType<TodoNadaModeloF>();
        }

        // PUT: api/TodoNadaModeloF/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutTodoNadaModeloF(int id, TodoNadaModeloF todoNada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != todoNada.Id)
            {
                return BadRequest();
            }
            var modeloExistente = db.ModeloFinanciacion.OfType<TodoNadaModeloF>().FirstOrDefault(m => m.Id == id);

            if (modeloExistente == null)
            {
                return NotFound();
            }

            try
            {
                db.Entry(modeloExistente).CurrentValues.SetValues(todoNada);
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodoNadaModeloFExists(id))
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

        // POST: api/TodoNadaModeloF
        [ResponseType(typeof(TodoNadaModeloF))]
        public IHttpActionResult PostTodoNadaModeloF(TodoNadaModeloF todoNada)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                db.ModeloFinanciacion.Add(todoNada);
                db.SaveChanges();
                return CreatedAtRoute("DefaultApi", new { id = todoNada.Id }, todoNada);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: api/TodoNadaModeloF/5
        [ResponseType(typeof(TodoNadaModeloF))]
        public IHttpActionResult DeleteTodoNadaModeloF(int id)
        {
            TodoNadaModeloF TodoNada = db.ModeloFinanciacion
                                              .OfType<TodoNadaModeloF>()
                                              .FirstOrDefault(m => m.Id == id);

            if (TodoNada == null)
            {
                return NotFound();
            }

            db.ModeloFinanciacion.Remove(TodoNada);
            db.SaveChanges();

            return Ok(TodoNada);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool TodoNadaModeloFExists(int id)
        {
            return db.ModeloFinanciacion.Count(e => e.Id == id) > 0;
        }
    }
}