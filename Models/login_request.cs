using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace restaurantes_api.Models
{
    public class login_request
    {
        public string Mail { get; set; } // Correo del usuario
        public string Password { get; set; } // Contraseña del usuario
    }
}