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
    public class restaurants_tagsController : ApiController
    {
        private model_db db = new model_db();

        // GET: api/restaurants_tags
        public IQueryable<restaurants_tags> Getrestaurants_tags()
        {
            return db.restaurants_tags;
        }

        // GET: api/restaurants_tags/5
        [ResponseType(typeof(restaurants_tags))]
        public IHttpActionResult Getrestaurants_tags(int id)
        {
            restaurants_tags restaurants_tags = db.restaurants_tags.Find(id);
            if (restaurants_tags == null)
            {
                return NotFound();
            }

            return Ok(restaurants_tags);
        }

        // PUT: api/restaurants_tags/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putrestaurants_tags(int id, restaurants_tags restaurants_tags)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != restaurants_tags.id_restaurant_tag)
            {
                return BadRequest();
            }

            db.Entry(restaurants_tags).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!restaurants_tagsExists(id))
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

        // POST: api/restaurants_tags
        [ResponseType(typeof(restaurants_tags))]
        public IHttpActionResult Postrestaurants_tags(restaurants_tags restaurants_tags)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.restaurants_tags.Add(restaurants_tags);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = restaurants_tags.id_restaurant_tag }, restaurants_tags);
        }

        // DELETE: api/restaurants_tags/5
        [ResponseType(typeof(restaurants_tags))]
        public IHttpActionResult Deleterestaurants_tags(int id)
        {
            restaurants_tags restaurants_tags = db.restaurants_tags.Find(id);
            if (restaurants_tags == null)
            {
                return NotFound();
            }

            db.restaurants_tags.Remove(restaurants_tags);
            db.SaveChanges();

            return Ok(restaurants_tags);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool restaurants_tagsExists(int id)
        {
            return db.restaurants_tags.Count(e => e.id_restaurant_tag == id) > 0;
        }
    }
}