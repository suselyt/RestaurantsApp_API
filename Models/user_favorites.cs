namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class user_favorites
    {
        [Key]
        public int id_user_fav { get; set; }

        public int? fk_user { get; set; }

        public string google_places_id { get; set; }
    }
}
