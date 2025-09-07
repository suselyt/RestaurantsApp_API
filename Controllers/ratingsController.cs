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
using restaurantes_api.Models;

namespace restaurantes_api.Controllers
{
    public class ratingsController : ApiController
    {
        private model_db db = new model_db();

        // GET: api/ratings
        public IQueryable<rating> Getratings()
        {
            return db.ratings;
        }

        // GET: api/ratings/5
        [ResponseType(typeof(rating))]
        public IHttpActionResult Getrating(int id)
        {
            rating rating = db.ratings.Find(id);
            if (rating == null)
            {
                return NotFound();
            }

            return Ok(rating);
        }

        // PUT: api/ratings/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putrating(int id, rating rating)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != rating.id_rating)
            {
                return BadRequest();
            }

            db.Entry(rating).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ratingExists(id))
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

        // POST: api/ratings
        [ResponseType(typeof(rating))]
        public IHttpActionResult Postrating(rating rating)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.ratings.Add(rating);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = rating.id_rating }, rating);
        }

        // DELETE: api/ratings/5
        [ResponseType(typeof(rating))]
        public IHttpActionResult Deleterating(int id)
        {
            rating rating = db.ratings.Find(id);
            if (rating == null)
            {
                return NotFound();
            }

            db.ratings.Remove(rating);
            db.SaveChanges();

            return Ok(rating);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool ratingExists(int id)
        {
            return db.ratings.Count(e => e.id_rating == id) > 0;
        }
    }
}