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
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using restaurantes_api.Services;
using restaurantes_api.Filters;
using System.Text.RegularExpressions;
using BCrypt.Net;
using System.Web.Helpers;
using System.ComponentModel.DataAnnotations;


namespace restaurantes_api.Controllers
{
    public class usersController : ApiController
    {
        private model_db db = new model_db();
        private readonly JwtService _jwtService;

        //usar el servicio de los tokens
        public usersController()
        {
            _jwtService = new JwtService("restaurantones"); // Clave secreta para firmar el token
        }

        // GET: api/users
        public IQueryable<user> Getusers()
        {
            return db.users;
        }

        // GET: api/users/5
        [ResponseType(typeof(user))]
        public IHttpActionResult Getuser(int id)
        {
            user user = db.users.Find(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }


        // GET: api/users/registrationDate
        [JwtAuthentication]
        [HttpGet]
        [Route("api/users/registrationDate")]
        public IHttpActionResult Getuser()
        {
            var identity = (ClaimsIdentity)User.Identity;
            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
            {
                return BadRequest("Usuario no válido."); // 400 Bad Request
            }

            var user = db.users.FirstOrDefault(u => u.id_user == userId);
            if (user == null)
            {
                return NotFound(); // Usuario no encontrado
            }

            DateTime registrationDate = user.registration_date.Value;
            DateTime currentDate = DateTime.Now;
            Console.WriteLine($"Fecha de registro: {user.registration_date.Value}");
            Console.WriteLine($"Fecha actual: {currentDate}");

            TimeSpan difference = currentDate - registrationDate;
            int activeDays = difference.Days;

            return Ok(new
            {
                registrationDate = registrationDate,
                activeDays = activeDays
            });

        }
   
        // PUT: api/users/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putuser(int id, user user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != user.id_user)
            {
                return BadRequest();
            }

            db.Entry(user).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!userExists(id))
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


        // POST: api/users
        [ResponseType(typeof(user))]
        public IHttpActionResult Postuser(user user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // validación si el correo ya se usa
            var existingUser = db.users.FirstOrDefault(u => u.mail == user.mail);
            if (existingUser != null)
            {
                return Conflict(); 
            }

            //hashing de contrasena
            user.password = BCrypt.Net.BCrypt.HashPassword(user.password);

            db.users.Add(user);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = user.id_user }, user);
        }


        //POST: api/users/login
        [HttpPost]
        [Route("api/users/login")]
        public IHttpActionResult Login(login_request request)
        {
            // Buscar el usuario por correo
            var user = db.users.FirstOrDefault(u => u.mail == request.Mail);
            if (user == null)
            {
                return NotFound(); // Usuario no encontrado
            }

            // Verificar la contraseña
            bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.password);
            if (!isValidPassword)
            {
                return Unauthorized(); // Contraseña incorrecta
            }

            // Generar un token JWT
            var token = _jwtService.GenerateJwtToken(user.id_user);

            // Crear una instancia de JwtToken
            var jwtToken = new JwtToken
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddDays(7), // Fecha de expiración
                UserId = user.id_user,
                UserName = user.name
            };

            // Devolver el token al cliente
            return Ok(jwtToken);
        }


        // DELETE: api/users/deleteAccount
        [JwtAuthentication]
        [HttpDelete]
        [Route("api/users/deleteAccount")]
        [ResponseType(typeof(user))]
        public IHttpActionResult DeleteUser([FromBody] DeleteAccountRequest request)
        {
            try
            {
                // Obtén el ID del usuario desde el token JWT
                var identity = (ClaimsIdentity)User.Identity;
                var idUserClaim = identity.FindFirst("id_user");

                if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
                {
                    return BadRequest("Usuario no válido."); // 400 Bad Request
                }

                if (string.IsNullOrWhiteSpace(request.Password))
                {
                    return BadRequest("La contraseña no puede estar vacía."); // 400 Bad Request
                }

                // Busca al usuario en la base de datos
                user user = db.users.Find(userId);
                if (user == null)
                {
                    return NotFound(); // 404 Not Found
                }

                // Verifica que la contraseña actual sea correcta
                bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.password);
                if (!isValidPassword)
                {
                    return BadRequest("La contraseña es incorrecta."); // 400 Bad Request
                }

                // Elimina al usuario
                db.users.Remove(user);
                db.SaveChanges();

                return Ok(user); // 200 OK
            }
            catch (Exception ex)
            {
                return InternalServerError(ex); // 500 Internal Server Error
            }
        }


        // PUT: api/users/updateName
        [JwtAuthentication]
        [HttpPut]
        [Route("api/users/updateName")]
        public IHttpActionResult UpdateName([FromBody] UpdateNameRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest("El nombre no puede estar vacío."); // 400 Bad Request
            }

            if (request.Name.Length > 100)
            {
                return BadRequest("El nombre no puede exceder los 100 caracteres."); // 400 Bad Request
            }

            if (!Regex.IsMatch(request.Name, @"^[a-zA-Z\s]+$"))
            {
                return BadRequest("El nombre solo puede contener letras y espacios."); // 400 Bad Request
            }

            var identity = (ClaimsIdentity)User.Identity;
            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
            {
                return Unauthorized(); // 401 Unauthorized 
            }

            var user = db.users
                .FirstOrDefault(u => u.id_user == userId);

            if (user == null)
            {
                return NotFound(); // 404 Not Found
            }

            user.name = request.Name;

            db.SaveChanges();
            return Ok(new { Name = user.name });

        }


        // PUT: api/users/updatePassword
        [JwtAuthentication]
        [HttpPut]
        [Route("api/users/updatePassword")]
        public IHttpActionResult UpdatePassword([FromBody] UpdatePasswordRequest request)
        {
            // Validar que la nueva contraseña no esté vacía
            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest("La nueva contraseña no puede estar vacía."); // 400 Bad Request
            }

            // Obtener el ID del usuario desde el token JWT
            var identity = (ClaimsIdentity)User.Identity;
            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
            {
                return BadRequest("Usuario no válido."); // 400 Bad Request
            }

            // Buscar al usuario en la base de datos
            var user = db.users.FirstOrDefault(u => u.id_user == userId);

            if (user == null)
            {
                return NotFound(); // 404 Not Found
            }

            // Verificar que la contraseña actual sea correcta
            bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.password);
            if (!isValidPassword)
            {
                return BadRequest("La contraseña actual es incorrecta."); // 400 Bad Request
            }

            // Hashear y guardar la nueva contraseña
            user.password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            try
            {
                db.SaveChanges();
                return Ok(new { Message = "Contraseña actualizada correctamente." }); // 200 OK
            }
            catch (Exception ex)
            {
                return InternalServerError(ex); // 500 Internal Server Error
            }
        }


        // PUT: api/users/updateMail
        [JwtAuthentication]
        [HttpPut]
        [Route("api/users/updateMail")]
        public IHttpActionResult UpdateMail([FromBody] UpdateMailRequest request)
        {
            // Validar que el nuevo correo no esté vacío
            if (string.IsNullOrWhiteSpace(request.NewMail))
            {
                return BadRequest("El correo no puede estar vacío."); // 400 Bad Request
            }

            // Validar que el nuevo correo sea válido
            if (!IsValidEmail(request.NewMail))
            {
                return BadRequest("El nuevo correo electrónico no es válido."); // 400 Bad Request
            }

            // Obtener el ID del usuario desde el token JWT
            var identity = (ClaimsIdentity)User.Identity;
            var idUserClaim = identity.FindFirst("id_user");

            if (idUserClaim == null || !int.TryParse(idUserClaim.Value, out int userId))
            {
                return BadRequest("Usuario no válido."); // 400 Bad Request
            }

            // Buscar al usuario en la base de datos
            var user = db.users.FirstOrDefault(u => u.id_user == userId);

            if (user == null)
            {
                return NotFound(); // 404 Not Found
            }

            // Verificar que la contraseña no esté vacía
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest("La contraseña no puede estar vacía."); // 400 Bad Request
            }

            // Verificar que la contraseña actual sea correcta
            bool isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.password);
            if (!isValidPassword)
            {
                return BadRequest("La contraseña es incorrecta."); // 400 Bad Request
            }

            // Verificar que el nuevo correo no esté en uso por otro usuario
            var existingUserWithEmail = db.users.FirstOrDefault(u => u.mail == request.NewMail);
            if (existingUserWithEmail != null)
            {
                return BadRequest("El correo electrónico ya está en uso."); // 400 Bad Request
            }

            // Actualizar el correo
            user.mail = request.NewMail;

            try
            {
                db.SaveChanges();
                return Ok(new { Mail = user.mail }); // 200 OK
            }
            catch (Exception ex)
            {
                return InternalServerError(ex); // 500 Internal Server Error
            }
        }


        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        private bool userExists(int id)
        {
            return db.users.Count(e => e.id_user == id) > 0;
        }
        public class DeleteAccountRequest
        {
            public string Password { get; set; }
        }
        public class UpdatePasswordRequest
        {
            public string Password { get; set; }
            public string NewPassword { get; set; }
        }
        public class UpdateNameRequest
        {
            public string Name { get; set; }
        }
        public class UpdateMailRequest
        {
            public string Password { get; set; }
            public string NewMail { get; set; }
        }

    }


}