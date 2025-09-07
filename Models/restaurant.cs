namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class restaurant
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public restaurant()
        {
            menus = new HashSet<menu>();
            ratings = new HashSet<rating>();
            restaurant_pictures = new HashSet<restaurant_pictures>();
            restaurants_tags = new HashSet<restaurants_tags>();
            schedules = new HashSet<schedule>();
        }

        [Key]
        public int id_restaurant { get; set; }

        [Column("restaurant")]
        [Required]
        [StringLength(255)]
        public string restaurant1 { get; set; }

        [Required]
        [StringLength(255)]
        public string address { get; set; }

        public decimal? latitud { get; set; }

        public decimal? longitud { get; set; }

        [StringLength(20)]
        public string phone { get; set; }

        [StringLength(255)]
        public string site { get; set; }

        [StringLength(50)]
        public string price { get; set; }

        public decimal? rating { get; set; }

        public int fk_category { get; set; }

        public string place_id { get; set; }

        public virtual category category { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<menu> menus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<rating> ratings { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<restaurant_pictures> restaurant_pictures { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<restaurants_tags> restaurants_tags { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<schedule> schedules { get; set; }
    }
}
