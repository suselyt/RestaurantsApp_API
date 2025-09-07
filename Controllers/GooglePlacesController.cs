using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using restaurantes_api.Models;
using restaurantes_api.Services;

namespace restaurantes_api.Controllers
{
    public class GooglePlacesController : ApiController
    {
        private readonly GooglePlacesService _googlePlacesService;

        public GooglePlacesController(GooglePlacesService googlePlacesService)
        {
            _googlePlacesService = googlePlacesService;
        }

        public GooglePlacesController()
        {
            var apiKey = "AIzaSyD6QLuLcwzfi5asdRZwDExE2syXvWNgBbk"; 
            var context = new model_db(); 
            _googlePlacesService = new GooglePlacesService(apiKey, context);
        }

        [HttpPost]
        [Route("api/import")]
        public async Task<IHttpActionResult> ImportPlaces([FromUri] string city, [FromUri] string placeType)
        {
            if (string.IsNullOrEmpty(city) || string.IsNullOrEmpty(placeType))
            {
                return BadRequest("Debe proporcionar una ciudad y un tipo de lugar.");
            }

            var result = await _googlePlacesService.ImportRestaurantsFromGoogle(city, placeType);
            return Ok(result);

        }

        [HttpPost]
        [Route("api/insert-manual")]
        public async Task<IHttpActionResult> InsertManualRestaurant()
        {
            await _googlePlacesService.InsertManualRestaurant();
            return Ok("Restaurante manual insertado correctamente.");
        }

    }
}
