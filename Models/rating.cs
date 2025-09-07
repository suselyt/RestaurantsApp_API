namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class rating
    {
        [Key]
        public int id_rating { get; set; }

        public int fk_restaurant { get; set; }

        public int fk_user { get; set; }

        public decimal grade { get; set; }

        [StringLength(500)]
        public string comment { get; set; }

        public DateTime? date { get; set; }

        public virtual restaurant restaurant { get; set; }

        public virtual user user { get; set; }
    }
}
