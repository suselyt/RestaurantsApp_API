using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace restaurantes_api.Models
{
    public partial class model_db : DbContext
    {
        public model_db()
            : base("name=model_db")
        {
        }

        public virtual DbSet<category> categories { get; set; }
        public virtual DbSet<favorite> favorites { get; set; }
        public virtual DbSet<menu> menus { get; set; }
        public virtual DbSet<rating> ratings { get; set; }
        public virtual DbSet<restaurant_pictures> restaurant_pictures { get; set; }
        public virtual DbSet<restaurant> restaurants { get; set; }
        public virtual DbSet<restaurants_tags> restaurants_tags { get; set; }
        public virtual DbSet<schedule> schedules { get; set; }
        public virtual DbSet<tag> tags { get; set; }
        public virtual DbSet<user> users { get; set; }
        public virtual DbSet<users_stats> users_stats { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<category>()
                .HasMany(e => e.restaurants)
                .WithRequired(e => e.category)
                .HasForeignKey(e => e.fk_category)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<rating>()
                .Property(e => e.grade)
                .HasPrecision(3, 2);

            modelBuilder.Entity<restaurant>()
                .Property(e => e.latitud)
                .HasPrecision(9, 6);

            modelBuilder.Entity<restaurant>()
                .Property(e => e.longitud)
                .HasPrecision(9, 6);

            modelBuilder.Entity<restaurant>()
                .Property(e => e.rating)
                .HasPrecision(3, 2);

            modelBuilder.Entity<restaurant>()
                .HasMany(e => e.menus)
                .WithRequired(e => e.restaurant)
                .HasForeignKey(e => e.fk_restaurant);

            modelBuilder.Entity<restaurant>()
                .HasMany(e => e.ratings)
                .WithRequired(e => e.restaurant)
                .HasForeignKey(e => e.fk_restaurant);

            modelBuilder.Entity<restaurant>()
                .HasMany(e => e.restaurant_pictures)
                .WithRequired(e => e.restaurant)
                .HasForeignKey(e => e.fk_restaurant);

            modelBuilder.Entity<restaurant>()
                .HasMany(e => e.restaurants_tags)
                .WithRequired(e => e.restaurant)
                .HasForeignKey(e => e.fk_restaurant);

            modelBuilder.Entity<restaurant>()
                .HasMany(e => e.schedules)
                .WithRequired(e => e.restaurant)
                .HasForeignKey(e => e.fk_restaurant);

            modelBuilder.Entity<tag>()
                .HasMany(e => e.restaurants_tags)
                .WithRequired(e => e.tag)
                .HasForeignKey(e => e.fk_tag);

            modelBuilder.Entity<user>()
                .HasMany(e => e.favorites)
                .WithRequired(e => e.user)
                .HasForeignKey(e => e.fk_user)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<user>()
                .HasMany(e => e.ratings)
                .WithRequired(e => e.user)
                .HasForeignKey(e => e.fk_user);

            modelBuilder.Entity<user>()
                .HasMany(e => e.users_stats)
                .WithRequired(e => e.user)
                .HasForeignKey(e => e.fk_user);
        }
    }
}
