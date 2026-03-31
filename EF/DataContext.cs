using Microsoft.EntityFrameworkCore;
using Olympiads.EF.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Olympiads.EF
{
    public class DataContext : DbContext
    {
        
        public DbSet<Athlete> Athletes {  get; set; }
        public DbSet<City> Cities {  get; set; }
        public DbSet<Country> Countries {  get; set; }
        public DbSet<Olympiad> Olympiads {  get; set; }
        public DbSet<Result> Results {  get; set; }
        public DbSet<Sport> Sports {  get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Кажемо EntityFramework що у якості провайдера БД 
            // використовуємо Microsoft SQL Server
            // налаштовуємо логування(тільки вивод SQL-запитів)
            optionsBuilder.UseSqlServer(
                @"Data Source=(LocalDB)\MSSQLLocalDB;
                Initial Catalog=Olympiads_App;
                Integrated Security=True")
                .LogTo(Console.WriteLine, new[] { Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted })
                .EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Athlete>()
            .HasOne(a => a.Olympiad)
            .WithMany(o => o.Athletes)
            .HasForeignKey(a => a.OlympiadId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Athlete>()
            .HasOne(a => a.Sport)
            .WithMany(s => s.Athletes)
            .HasForeignKey(a => a.SportId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Result>()
            .HasOne(r => r.Olympiad)
            .WithMany(o => o.Results)
            .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Athlete>()
                .HasOne(a => a.Country)
                .WithMany(c => c.Athletes)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Olympiad>()
                .HasOne(o => o.Country)
                .WithMany(c => c.Olympiads)
                .HasForeignKey(o => o.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Olympiad>()
                .HasOne(o => o.Country)
                .WithMany(c => c.Olympiads)
                .HasForeignKey(o => o.CountryId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Olympiad>()
                .HasOne(o => o.City)
                .WithMany(c => c.Olympiads)
                .HasForeignKey(o => o.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            
            modelBuilder.Entity<City>()
                .HasOne(c => c.Country)
                .WithMany(cn => cn.Cities)
                .HasForeignKey(c => c.CountryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
