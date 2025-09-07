namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class users_stats
    {
        [Key]
        public int id_user_stat { get; set; }

        public int fk_user { get; set; }

        public int? visited_restaurants { get; set; }

        public int? favorite_restaurants { get; set; }

        public virtual user user { get; set; }
    }
}
