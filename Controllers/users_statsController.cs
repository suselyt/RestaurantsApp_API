using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Description;
using restaurantes_api.Filters;
using restaurantes_api.Models;

namespace restaurantes_api.Controllers
{
    public class users_statsController : ApiController
    {
        private model_db db = new model_db();

        // GET: api/users_stats
        public IQueryable<users_stats> Getusers_stats()
        {
            return db.users_stats;
        }

        // GET: api/users_stats/5
        [ResponseType(typeof(users_stats))]
        public IHttpActionResult Getusers_stats(int id)
        {
            users_stats users_stats = db.users_stats.Find(id);
            if (users_stats == null)
            {
                return NotFound();
            }

            return Ok(users_stats);
        }

        // PUT: api/users_stats/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putusers_stats(int id, users_stats users_stats)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != users_stats.id_user_stat)
            {
                return BadRequest();
            }

            db.Entry(users_stats).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!users_statsExists(id))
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

        // POST: api/users_stats
        [ResponseType(typeof(users_stats))]
        public IHttpActionResult Postusers_stats(users_stats users_stats)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.users_stats.Add(users_stats);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = users_stats.id_user_stat }, users_stats);
        }

        // DELETE: api/users_stats/5
        [ResponseType(typeof(users_stats))]
        public IHttpActionResult Deleteusers_stats(int id)
        {
            users_stats users_stats = db.users_stats.Find(id);
            if (users_stats == null)
            {
                return NotFound();
            }

            db.users_stats.Remove(users_stats);
            db.SaveChanges();

            return Ok(users_stats);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool users_statsExists(int id)
        {
            return db.users_stats.Count(e => e.id_user_stat == id) > 0;
        }
    }
}