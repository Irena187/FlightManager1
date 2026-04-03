using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

/// <summary>
///The FlightDbContext class represents the database context of the application, managing entities like flights, passengers, and users.
///It configures the database connection, defines tables and their mappings, and integrates with ASP.NET Identity.Additionally,
///it overrides SaveChanges() to automatically validate all entities using Data Annotations before saving them to the database.
/// </summary>
/// 
namespace FlightManager.Data.Models;

public partial class FlightDbContext : IdentityDbContext<Userr>
{
    public FlightDbContext()
    {
    }

    public FlightDbContext(DbContextOptions<FlightDbContext> options)
             : base(options) { }

    public virtual DbSet<Flight> Flights { get; set; }

    public virtual DbSet<Passenger> Passengers { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=flightDB;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Flight>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__flights__3213E83FFE1697A2");

            entity.ToTable("flights");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AircraftId)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("aircraft_id");
            entity.Property(e => e.AircraftType)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("aircraft_type");
            entity.Property(e => e.ArrivalLocation)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("arrival_location");
            entity.Property(e => e.ArrivalTime)
                .HasColumnType("datetime")
                .HasColumnName("arrival_time");
            entity.Property(e => e.AvailableBusinessSeats).HasColumnName("available_business_seats");
            entity.Property(e => e.AvailableEconomySeats).HasColumnName("available_economy_seats");
            entity.Property(e => e.DepartureLocation)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("departure_location");
            entity.Property(e => e.DepartureTime)
                .HasColumnType("datetime")
                .HasColumnName("departure_time");
            entity.Property(e => e.PilotName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("pilot_name");
        });

        modelBuilder.Entity<Passenger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__passenge__3213E83F47A5298E");

            entity.ToTable("passengers");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FirstName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("middle_name");
            entity.Property(e => e.NationalId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("national_id");
            entity.Property(e => e.Nationality)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("nationality");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("phone_number");
            entity.Property(e => e.TicketClass)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("ticket_class");
        });

        modelBuilder.Entity<Userr>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83FA19C25DE");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.NationalId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("national_id");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(45)
                .IsUnicode(false)
                .HasColumnName("phone_number");
        });

        OnModelCreatingPartial(modelBuilder);
    }
    public override int SaveChanges()
    {
        ValidateEntities();
        return base.SaveChanges();
    }

    private void ValidateEntities()
    {
        var entities = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added ||
                        e.State == EntityState.Modified)
            .Select(e => e.Entity);

        foreach (var entity in entities)
        {
            var context = new ValidationContext(entity);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(entity, context, results, true))
            {
                var errors = string.Join(", ", results.Select(r => r.ErrorMessage));
                throw new ValidationException(errors);
            }
        }
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
