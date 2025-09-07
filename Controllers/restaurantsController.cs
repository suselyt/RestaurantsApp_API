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
    public class restaurantsController : ApiController
    {
        private model_db db = new model_db();

        // GET: api/restaurants
        public IQueryable<restaurant> Getrestaurants()
        {
            return db.restaurants;
        }

        // GET: api/restaurants/5
        [ResponseType(typeof(restaurant))]
        public IHttpActionResult Getrestaurant(int id)
        {
            restaurant restaurant = db.restaurants.Find(id);
            if (restaurant == null)
            {
                return NotFound();
            }

            return Ok(restaurant);
        }

        // PUT: api/restaurants/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putrestaurant(int id, restaurant restaurant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != restaurant.id_restaurant)
            {
                return BadRequest();
            }

            db.Entry(restaurant).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!restaurantExists(id))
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

        // POST: api/restaurants
        [ResponseType(typeof(restaurant))]
        public IHttpActionResult Postrestaurant(restaurant restaurant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.restaurants.Add(restaurant);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = restaurant.id_restaurant }, restaurant);
        }

        // DELETE: api/restaurants/5
        [ResponseType(typeof(restaurant))]
        public IHttpActionResult Deleterestaurant(int id)
        {
            restaurant restaurant = db.restaurants.Find(id);
            if (restaurant == null)
            {
                return NotFound();
            }

            db.restaurants.Remove(restaurant);
            db.SaveChanges();

            return Ok(restaurant);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool restaurantExists(int id)
        {
            return db.restaurants.Count(e => e.id_restaurant == id) > 0;
        }
    }
}