namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class favorite
    {
        [Key]
        public int id_favorite { get; set; }

        public int fk_user { get; set; }

        [Required]
        public string id_google_places { get; set; }

        public virtual user user { get; set; }
    }
}
