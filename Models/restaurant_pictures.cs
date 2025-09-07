namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class restaurant_pictures
    {
        [Key]
        public int id_restaurant_pic { get; set; }

        public int fk_restaurant { get; set; }

        [Required]
        [StringLength(255)]
        public string url { get; set; }

        public virtual restaurant restaurant { get; set; }
    }
}
