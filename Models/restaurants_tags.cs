namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class restaurants_tags
    {
        [Key]
        public int id_restaurant_tag { get; set; }

        public int fk_restaurant { get; set; }

        public int fk_tag { get; set; }

        public virtual restaurant restaurant { get; set; }

        public virtual tag tag { get; set; }
    }
}
