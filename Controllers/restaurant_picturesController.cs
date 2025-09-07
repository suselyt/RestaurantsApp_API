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
    public class restaurant_picturesController : ApiController
    {
        private model_db db = new model_db();

        // GET: api/restaurant_pictures
        public IQueryable<restaurant_pictures> Getrestaurant_pictures()
        {
            return db.restaurant_pictures;
        }

        // GET: api/restaurant_pictures/5
        [ResponseType(typeof(restaurant_pictures))]
        public IHttpActionResult Getrestaurant_pictures(int id)
        {
            restaurant_pictures restaurant_pictures = db.restaurant_pictures.Find(id);
            if (restaurant_pictures == null)
            {
                return NotFound();
            }

            return Ok(restaurant_pictures);
        }

        // PUT: api/restaurant_pictures/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putrestaurant_pictures(int id, restaurant_pictures restaurant_pictures)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != restaurant_pictures.id_restaurant_pic)
            {
                return BadRequest();
            }

            db.Entry(restaurant_pictures).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!restaurant_picturesExists(id))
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

        // POST: api/restaurant_pictures
        [ResponseType(typeof(restaurant_pictures))]
        public IHttpActionResult Postrestaurant_pictures(restaurant_pictures restaurant_pictures)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.restaurant_pictures.Add(restaurant_pictures);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = restaurant_pictures.id_restaurant_pic }, restaurant_pictures);
        }

        // DELETE: api/restaurant_pictures/5
        [ResponseType(typeof(restaurant_pictures))]
        public IHttpActionResult Deleterestaurant_pictures(int id)
        {
            restaurant_pictures restaurant_pictures = db.restaurant_pictures.Find(id);
            if (restaurant_pictures == null)
            {
                return NotFound();
            }

            db.restaurant_pictures.Remove(restaurant_pictures);
            db.SaveChanges();

            return Ok(restaurant_pictures);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool restaurant_picturesExists(int id)
        {
            return db.restaurant_pictures.Count(e => e.id_restaurant_pic == id) > 0;
        }
    }
}