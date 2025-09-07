using Newtonsoft.Json.Linq;
using restaurantes_api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Diagnostics;


namespace restaurantes_api.Services
{
    public class GooglePlacesService
    {
        private readonly model_db _context;
        private readonly string _apiKey;

        public GooglePlacesService(string apiKey, model_db context)
        {
            _apiKey = apiKey;
            _context = context;
        }

        public async Task<string> ImportRestaurantsFromGoogle(string city, string placeType)
        {
            try
            {
                string url = $"https://maps.googleapis.com/maps/api/place/textsearch/json?query={placeType}+in+{city}&key={_apiKey}";
                string nextPageToken = null;
                int totalPlacesImported = 0;

                do
                {
                    if (!string.IsNullOrEmpty(nextPageToken))
                    {
                        // Espera 2 segundos antes de hacer la siguiente solicitud (requerido por Google)
                        await Task.Delay(2000);
                        url = $"https://maps.googleapis.com/maps/api/place/textsearch/json?pagetoken={nextPageToken}&key={_apiKey}";
                    }

                    using (HttpClient client = new HttpClient())
                    {
                        var response = await client.GetStringAsync(url);
                        var data = JsonConvert.DeserializeObject<GooglePlacesResponse>(response);

                        // Imprime la respuesta de la API
                        Debug.WriteLine("Respuesta de la API de Google Places:");
                        Debug.WriteLine(JsonConvert.SerializeObject(data, Formatting.Indented));

                        if (data?.Results != null)
                        {
                            foreach (var place in data.Results)
                            {
                                bool exists = _context.restaurants.Any(r => r.place_id == place.PlaceId);
                                if (exists)
                                {
                                    Debug.WriteLine($"Restaurante ya existe: {place.Name}");
                                    continue;
                                }

                                var restaurant = new restaurant
                                {
                                    restaurant1 = place.Name ?? "Nombre no disponible",
                                    address = place.FormattedAddress ?? "Dirección no disponible",
                                    latitud = (decimal?)(place.Geometry?.Location?.Lat),
                                    longitud = (decimal?)(place.Geometry?.Location?.Lng),
                                    rating = (decimal?)(place.Rating),
                                    fk_category = 2, // Categoría por defecto: "Sin Categoría"
                                    place_id = place.PlaceId
                                };

                                _context.restaurants.Add(restaurant);
                                Debug.WriteLine($"Restaurante agregado: {place.Name}");
                                totalPlacesImported++;
                            }

                            await _context.SaveChangesAsync();
                        }

                        // Obtén el token para la siguiente página
                        nextPageToken = data.NextPageToken;
                    }
                } while (!string.IsNullOrEmpty(nextPageToken));

                return $"Se importaron {totalPlacesImported} lugares de tipo {placeType} en {city} con éxito.";
            }

            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Recorre todas las entidades que fallaron en la validación
                foreach (var entityValidationError in ex.EntityValidationErrors)
                {
                    Debug.WriteLine($"Entidad: {entityValidationError.Entry.Entity.GetType().Name}");
                    foreach (var validationError in entityValidationError.ValidationErrors)
                    {
                        Debug.WriteLine($"  Propiedad: {validationError.PropertyName}");
                        Debug.WriteLine($"  Error: {validationError.ErrorMessage}");
                    }
                }
                return $"Error al importar restaurantes: {ex.Message}";
            }

            catch (Exception ex)
            {
                Debug.WriteLine($"Error al importar restaurantes: {ex.Message}");
                return $"Error al importar restaurantes: {ex.Message}";
            }

        }

        public async Task InsertManualRestaurant()
        {
            try
            {
                var restaurant = new restaurant
                {
                    restaurant1 = "Altomar Oyster Bar",
                    address = "Blvd. Miguel Hidalgo 400, Colinas del Pedregal, 88730 Reynosa, Tamps., México",
                    latitud = 26.0626732m,
                    longitud = -98.35010489999999m,
                    rating = 4.6m,
                    place_id = "ChIJF5A1Z0cFZYYR5ZUcwEXN5ck", // Usa un ID único
                    fk_category = 2 // Categoría por defecto: "Sin Categoría"
                };

                _context.restaurants.Add(restaurant);
                await _context.SaveChangesAsync();

                Console.WriteLine("Restaurante manual insertado correctamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al insertar restaurante manual: {ex.Message}");

            }
        }

        public async Task<PlaceResult> GetRestaurantDetailsAsync(string placeId)
        {
            var apiKey = "AIzaSyD6QLuLcwzfi5asdRZwDExE2syXvWNgBbk"; // Tu API Key de Google
            var requestUrl = $"https://maps.googleapis.com/maps/api/place/details/json?place_id={placeId}&fields=name,formatted_address,rating&key={apiKey}";

            using (var httpClient = new HttpClient())
            {
                try
                {
                    var response = await httpClient.GetAsync(requestUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        Debug.WriteLine($"Respuesta de la API para placeId {placeId}: {json}");

                        var result = JsonConvert.DeserializeObject<GooglePlaceDetailsResponse>(json);

                        if (result?.Result != null && result.Status == "OK")
                        {
                            return result.Result;
                        }
                        else
                        {
                            Debug.WriteLine($"No se encontraron detalles para el placeId: {placeId}");
                            return null;
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"Error en la solicitud a la API de Google Places: {response.StatusCode}");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Excepción en GetRestaurantDetailsAsync: {ex.Message}");
                    return null;
                }
            }
        }


        public class GooglePlacesResponse
        {
            [JsonProperty("results")] // Mapea el campo "results" del JSON
            public List<PlaceResult> Results { get; set; }

            [JsonProperty("next_page_token")] // Mapea el campo "next_page_token" del JSON
            public string NextPageToken { get; set; }
        }

        public class PlaceResult
        {
            [JsonProperty("name")] // Mapea el campo "name" del JSON
            public string Name { get; set; }

            [JsonProperty("formatted_address")] // Mapea el campo "formatted_address" del JSON
            public string FormattedAddress { get; set; }

            [JsonProperty("geometry")] // Mapea el campo "geometry" del JSON
            public Geometry Geometry { get; set; }

            [JsonProperty("rating")] // Mapea el campo "rating" del JSON
            public double Rating { get; set; }

            [JsonProperty("place_id")] // Mapea el campo "place_id" del JSON
            public string PlaceId { get; set; }
        }

        public class Geometry
        {
            [JsonProperty("location")] // Mapea el campo "location" del JSON
            public Location Location { get; set; }
        }

        public class Location
        {
            [JsonProperty("lat")] // Mapea el campo "lat" del JSON
            public double Lat { get; set; }

            [JsonProperty("lng")] // Mapea el campo "lng" del JSON
            public double Lng { get; set; }
        }

        public class GooglePlaceDetailsResponse
        {
            [JsonProperty("result")] // Mapea el campo "result" del JSON
            public PlaceResult Result { get; set; }

            [JsonProperty("status")] // Mapea el campo "status" del JSON
            public string Status { get; set; }
        }



    }

}