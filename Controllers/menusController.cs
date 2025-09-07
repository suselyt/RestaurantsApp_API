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
    public class menusController : ApiController
    {
        private model_db db = new model_db();

        // GET: api/menus
        public IQueryable<menu> Getmenus()
        {
            return db.menus;
        }

        // GET: api/menus/5
        [ResponseType(typeof(menu))]
        public IHttpActionResult Getmenu(int id)
        {
            menu menu = db.menus.Find(id);
            if (menu == null)
            {
                return NotFound();
            }

            return Ok(menu);
        }

        // PUT: api/menus/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putmenu(int id, menu menu)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != menu.id_menu)
            {
                return BadRequest();
            }

            db.Entry(menu).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!menuExists(id))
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

        // POST: api/menus
        [ResponseType(typeof(menu))]
        public IHttpActionResult Postmenu(menu menu)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.menus.Add(menu);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = menu.id_menu }, menu);
        }

        // DELETE: api/menus/5
        [ResponseType(typeof(menu))]
        public IHttpActionResult Deletemenu(int id)
        {
            menu menu = db.menus.Find(id);
            if (menu == null)
            {
                return NotFound();
            }

            db.menus.Remove(menu);
            db.SaveChanges();

            return Ok(menu);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool menuExists(int id)
        {
            return db.menus.Count(e => e.id_menu == id) > 0;
        }
    }
}