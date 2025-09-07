using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Description;
using restaurantes_api.Filters;
using restaurantes_api.Models;
using restaurantes_api.Services;
using System.Threading.Tasks;

namespace restaurantes_api.Controllers
{
    public class favoritesController : ApiController
    {
        private model_db db = new model_db();
        private readonly GooglePlacesService _googlePlacesService;

        public favoritesController()
        {
            var apiKey = "AIzaSyD6QLuLcwzfi5asdRZwDExE2syXvWNgBbk"; // Tu API Key de Google
            _googlePlacesService = new GooglePlacesService(apiKey, db);
        }

        // GET: api/favorites
        [JwtAuthentication]
        [HttpGet]
        public async Task<IHttpActionResult> GetFavorites()
        {
            try
            {
                var identity = (ClaimsIdentity)User.Identity;
                var idUserClaim = identity.FindFirst("id_user");

                if (idUserClaim == null)
                {
                    return Unauthorized(); // 401 Unauthorized si no se encuentra el claim
                }

                if (!int.TryParse(idUserClaim.Value, out int userId))
                {
                    return BadRequest("Invalid user ID."); // 400 Bad Request si el ID no es válido
                }

                // Obtener los favoritos del usuario (id_favorite e id_google_places)
                var userFavorites = db.favorites
                    .Where(x => x.fk_user == userId)
                    .Select(f => new
                    {
                        id_favorite = f.id_favorite, // Incluir el id_favorite
                        id_google_places = f.id_google_places
                    })
                    .ToList();

                if (!userFavorites.Any())
                {
                    return NotFound(); // 404 Not Found si no hay favoritos
                }

                // Obtener los detalles de los restaurantes usando GooglePlacesService
                var favoritesWithDetails = new List<object>();
                foreach (var favorite in userFavorites)
                {
                    Debug.WriteLine($"Obteniendo detalles para el placeId: {favorite.id_google_places}");
                    var restaurantDetails = await _googlePlacesService.GetRestaurantDetailsAsync(favorite.id_google_places);

                    if (restaurantDetails == null)
                    {
                        Debug.WriteLine($"No se encontraron detalles para el placeId: {favorite.id_google_places}");
                        continue; // Saltar a la siguiente iteración si no hay detalles
                    }

                    Debug.WriteLine($"Detalles encontrados para el placeId: {favorite.id_google_places}");
                    Debug.WriteLine($"Nombre: {restaurantDetails.Name}");
                    Debug.WriteLine($"Dirección: {restaurantDetails.FormattedAddress}");
                    Debug.WriteLine($"Rating: {restaurantDetails.Rating}");

                    favoritesWithDetails.Add(new
                    {
                        id_favorite = favorite.id_favorite, // Incluir el id_favorite en la respuesta
                        placeId = restaurantDetails.PlaceId,
                        name = restaurantDetails.Name,
                        address = restaurantDetails.FormattedAddress,
                        rating = restaurantDetails.Rating
                    });
                }

                if (!favoritesWithDetails.Any())
                {
                    return NotFound(); // 404 Not Found si no se encontraron detalles para ningún favorito
                }

                return Ok(favoritesWithDetails); // 200 OK con la lista de favoritos y detalles
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here
                Debug.WriteLine($"Excepción: {ex.Message}");
                return InternalServerError(ex); // 500 Internal Server Error en caso de excepción
            }
        }


        //GET: api/favorites/countFavorites
        [JwtAuthentication]
        [HttpGet]
        [Route("api/favorites/countFavorites")]
        public IHttpActionResult GetFavoritesCount()
        {
            Debug.WriteLine("Llegó al método GetFavoritesCount");
            var identity = (ClaimsIdentity)User.Identity;
            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
            {
                Debug.WriteLine("Usuario no válido");
                return BadRequest("Usuario no válido."); // 400 Bad Request
            }

            var user = db.users.FirstOrDefault(u => u.id_user == userId);
            if (user == null)
            {
                Debug.WriteLine("Usuario no encontrado");
                return NotFound(); // Usuario no encontrado
            }

            int countFavs = db.favorites
                .Count(fav => fav.fk_user == userId);

            Debug.WriteLine($"favoritos: {countFavs}");

            return Ok(countFavs);
        }


        // GET: api/favorites/5
        [ResponseType(typeof(favorite))]
        public IHttpActionResult Getfavorite(int id)
        {
            favorite favorite = db.favorites.Find(id);
            if (favorite == null)
            {
                return NotFound();
            }

            return Ok(favorite);
        }

        // PUT: api/favorites/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putfavorite(int id, favorite favorite)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != favorite.id_favorite)
            {
                return BadRequest();
            }

            db.Entry(favorite).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!favoriteExists(id))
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

        // POST: api/favorites
        [JwtAuthentication]
        [ResponseType(typeof(favorite))]
        public IHttpActionResult Postfavorite(favorite favorite)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var identity = (ClaimsIdentity)User.Identity;
            Debug.WriteLine("Claims del usuario:");

            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null)
            {
                return Unauthorized(); // El claim "id_user" no está presente en el token
            }

            int userId = int.Parse(idUserClaim.Value);

            bool alreadyExists = db.favorites
                .Any(f => f.fk_user == userId && f.id_google_places == favorite.id_google_places);

            if (alreadyExists)
            {
                return BadRequest("El restaurante ya está en favoritos.");
            }

            favorite.fk_user = userId;
            db.favorites.Add(favorite);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = favorite.id_favorite }, favorite);
        }

        [HttpDelete]
        [JwtAuthentication] // Asegúrate de que este atributo valide el token JWT
        public IHttpActionResult Deletefavorite(int id)
        {
            // Obtener el ID del usuario desde el token
            var identity = (ClaimsIdentity)User.Identity;
            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
            {
                return Unauthorized(); // 401 Unauthorized si no hay un ID de usuario válido
            }

            // Buscar el favorito en la base de datos
            var favorite = db.favorites
                .FirstOrDefault(f => f.id_favorite == id && f.fk_user == userId);

            if (favorite == null)
            {
                return NotFound(); // 404 Not Found si no se encuentra el favorito
            }

            // Eliminar el favorito
            db.favorites.Remove(favorite);
            db.SaveChanges();

            return Ok(favorite); // 200 OK con el favorito eliminado
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool favoriteExists(int id)
        {
            return db.favorites.Count(e => e.id_favorite == id) > 0;
        }
    }
}