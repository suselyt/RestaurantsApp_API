using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using restaurantes_api.Services;

namespace restaurantes_api.Filters
{
    public class JwtAuthenticationAttribute : AuthorizeAttribute
    {
        private readonly JwtService _jwtService = new JwtService("1.CrearUnaClaveSecretaDe256MeTieneHarta.9?");

        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            // Obtener el token del encabezado de la solicitud
            var authHeader = actionContext.Request.Headers.Authorization;
            if (authHeader == null || authHeader.Scheme != "Bearer")
            {
                actionContext.Response = actionContext.Request.CreateErrorResponse(
                    HttpStatusCode.Unauthorized, "No se proporcionó un token.");
                return false; // No hay token
            }

            var token = authHeader.Parameter;
            if (string.IsNullOrEmpty(token))
            {
                actionContext.Response = actionContext.Request.CreateErrorResponse(
                    HttpStatusCode.Unauthorized, "Token vacío.");
                return false; // Token vacío
            }

            // Validar el token
            var principal = _jwtService.ValidateToken(token);
            if (principal == null)
            {
                Debug.WriteLine("Token no válido.");
                actionContext.Response = actionContext.Request.CreateErrorResponse(
                    HttpStatusCode.Unauthorized, "Token no válido.");
                return false; // Token no válido
            }

            Debug.WriteLine("Claims del token:");
            foreach (var claim in principal.Claims)
            {
                Debug.WriteLine($"{claim.Type}: {claim.Value}");
            }

            // Asignar el usuario autenticado al contexto de la solicitud
            actionContext.RequestContext.Principal = principal;
            return true;
        }
    }
}