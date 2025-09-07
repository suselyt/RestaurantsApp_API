namespace restaurantes_api.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class schedule
    {
        public int id { get; set; }

        public int fk_restaurant { get; set; }

        public int weekday { get; set; }

        public TimeSpan open_time { get; set; }

        public TimeSpan close_time { get; set; }

        public virtual restaurant restaurant { get; set; }
    }
}
