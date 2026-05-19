using Microsoft.EntityFrameworkCore;
using System;

namespace App1
{
    public class FitnessDbContext : DbContext
    {
        public DbSet<FitnessActivity> Activities { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Use a local SQLite database file named fitnesstracker.db in the app folder
            var dbPath = System.IO.Path.Combine(AppContext.BaseDirectory, "fitnesstracker.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}
