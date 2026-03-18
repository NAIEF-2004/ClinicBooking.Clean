using ClinicBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicBooking.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Speciality> Specialities => Set<Speciality>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.Email)
            .IsUnique();

        modelBuilder.Entity<Patient>()
            .HasMany(p => p.Appointments)
            .WithOne(a => a.Patient)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.Speciality)
            .WithMany(s => s.Doctors)
            .HasForeignKey(d => d.SpecialityId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Clinic>()
            .HasMany(c => c.Doctors)
            .WithOne(d => d.Clinic)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Clinic>()
            .HasMany(c => c.Appointments)
            .WithOne(a => a.Clinic)
            .HasForeignKey(a => a.ClinicId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Category>()
            .HasMany(c => c.Appointments)
            .WithOne(a => a.Category)
            .HasForeignKey(a => a.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Category>()
            .HasData(
                new Category { Id = 1, CategoryName = "Check Up" },
                new Category { Id = 2, CategoryName = "Follow Up" },
                new Category { Id = 3, CategoryName = "Consultation" },
                new Category { Id = 4, CategoryName = "Other" }
            );

        modelBuilder.Entity<Speciality>()
            .HasData(
                new Speciality { Id = 1, Title = "Diagnostic medicine" },
                new Speciality { Id = 2, Title = "Endocrinology" },
                new Speciality { Id = 3, Title = "Surgical Resident" },
                new Speciality { Id = 4, Title = "General Surgeon" },
                new Speciality { Id = 5, Title = "Emergency medicine" },
                new Speciality { Id = 6, Title = "Dermatology" }
            );

        modelBuilder.Entity<Clinic>()
            .HasData(
                new Clinic { Id = 1, ClinicName = "Central Clinic" },
                new Clinic { Id = 2, ClinicName = "Private Clinic" }
            );

        modelBuilder.Entity<Doctor>()
            .HasData(
                new Doctor
                {
                    Id = 1,
                    FirstName = "Gregory",
                    LastName = "House",
                    SpecialityId = 1,
                    ClinicId = 1,
                    Image = "https://static0.colliderimages.com/wordpress/wp-content/uploads/2025/01/hugh-laurie_house_alone.jpg?q=49&fit=crop&w=825&dpr=2"
                },
                new Doctor
                {
                    Id = 2,
                    FirstName = "Lisa",
                    LastName = "Cuddy",
                    SpecialityId = 2,
                    ClinicId = 1,
                    Image = "https://static0.colliderimages.com/wordpress/wp-content/uploads/2024/02/house-md-lisa-cuddys-story.jpg?q=49&fit=crop&w=825&dpr=2"
                },
                new Doctor
                {
                    Id = 3,
                    FirstName = "Shaun",
                    LastName = "Murphy",
                    SpecialityId = 3,
                    ClinicId = 1,
                    Image = "https://static0.colliderimages.com/wordpress/wp-content/uploads/2024/02/freddie-highmore-the-good-doctor.jpg?q=70&fit=crop&w=825&dpr=1"
                },
                new Doctor
                {
                    Id = 4,
                    FirstName = "Meredith",
                    LastName = "Grey",
                    SpecialityId = 4,
                    ClinicId = 1,
                    Image = "https://static0.colliderimages.com/wordpress/wp-content/uploads/2022/06/greys-anatomy-meredith-ellen-pompeo-1524231242.jpeg?q=70&fit=crop&w=825&dpr=1"
                },
                new Doctor
                {
                    Id = 5,
                    FirstName = "John",
                    LastName = "Carter",
                    SpecialityId = 5,
                    ClinicId = 2,
                    Image = "https://static0.colliderimages.com/wordpress/wp-content/uploads/2025/07/john-return.jpg?q=70&fit=crop&w=825&dpr=1"
                }
            );

        base.OnModelCreating(modelBuilder);
    }
}

