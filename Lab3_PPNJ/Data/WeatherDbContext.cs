using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab3_PPNJ.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3_PPNJ.Data
{
    internal class WeatherDbContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<WeatherRecord> WeatherRecords { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=weather.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>()
                .HasMany(c => c.WeatherRecords)
                .WithOne(w => w.City)
                .HasForeignKey(w => w.CityId);

            modelBuilder.Entity<City>()
                .HasIndex(c => c.Name)
                .IsUnique();
        }
    }
}
