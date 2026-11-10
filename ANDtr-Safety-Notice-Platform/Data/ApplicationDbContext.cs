
using System;
using ANDtr_Safety_Notice_Platform.Models;
using Microsoft.EntityFrameworkCore;

namespace ANDtr_Safety_Notice_Platform.Data
{
    public class ApplicationDbContext
        : Microsoft.EntityFrameworkCore.DbContext
    {
        public ApplicationDbContext(
         Microsoft.EntityFrameworkCore.DbContextOptions<ApplicationDbContext> options)
         : base(options)
        {
        }

        public Microsoft.EntityFrameworkCore.DbSet<Notice> Notices
            => Set<Notice>();

        public Microsoft.EntityFrameworkCore.DbSet<Manufacturer> Manufacturers
            => Set<Manufacturer>();

        public Microsoft.EntityFrameworkCore.DbSet<EquipmentType> EquipmentTypes
            => Set<EquipmentType>();

        protected override void OnModelCreating(
            Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // US06: Primary keys
            modelBuilder.Entity<Notice>()
                .HasKey(n => n.Notice_ID);

            modelBuilder.Entity<Manufacturer>()
                .HasKey(m => m.Manufacturer_ID);

            modelBuilder.Entity<EquipmentType>()
                .HasKey(e => e.EquipmentType_ID);

            // US06: Manufacturer relationship
            modelBuilder.Entity<Notice>()
                .HasOne(n => n.ManufacturerDetails)
                .WithMany(m => m.Notices)
                .HasForeignKey(n => n.Manufacturer_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // US06: Equipment type relationship
            modelBuilder.Entity<Notice>()
                .HasOne(n => n.EquipmentTypeDetails)
                .WithMany(e => e.Notices)
                .HasForeignKey(n => n.EquipmentType_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // Sample manufacturers
            modelBuilder.Entity<Manufacturer>().HasData(
                new Manufacturer
                {
                    Manufacturer_ID = 1,
                    Manufacturer_Name = "MediCorp"
                },
                new Manufacturer
                {
                    Manufacturer_ID = 2,
                    Manufacturer_Name = "BreathTech"
                },
                new Manufacturer
                {
                    Manufacturer_ID = 3,
                    Manufacturer_Name = "CardioSafe"
                }
            );

            // Sample equipment types
            modelBuilder.Entity<EquipmentType>().HasData(
                new EquipmentType
                {
                    EquipmentType_ID = 1,
                    Type_Name = "Infusion Pump"
                },
                new EquipmentType
                {
                    EquipmentType_ID = 2,
                    Type_Name = "Ventilator"
                },
                new EquipmentType
                {
                    EquipmentType_ID = 3,
                    Type_Name = "Defibrillator"
                }
            );

            // Sample notices
            modelBuilder.Entity<Notice>().HasData(
                new Notice
                {
                    Notice_ID = 1,
                    Title = "Infusion Pump Recall",
                    Summary = "Dosage error risk",
                    Manufacturer_ID = 1,
                    EquipmentType_ID = 1,
                    Manufacturer = "MediCorp",
                    EquipmentType = "Infusion Pump",
                    Severity = "High",
                    DatePublished = new DateTime(2026, 1, 1)
                },
                new Notice
                {
                    Notice_ID = 2,
                    Title = "Ventilator Software Update",
                    Summary = "Firmware bug fix",
                    Manufacturer_ID = 2,
                    EquipmentType_ID = 2,
                    Manufacturer = "BreathTech",
                    EquipmentType = "Ventilator",
                    Severity = "Medium",
                    DatePublished = new DateTime(2026, 1, 2)
                },
                new Notice
                {
                    Notice_ID = 3,
                    Title = "Defibrillator Battery Alert",
                    Summary = "Battery may fail early",
                    Manufacturer_ID = 3,
                    EquipmentType_ID = 3,
                    Manufacturer = "CardioSafe",
                    EquipmentType = "Defibrillator",
                    Severity = "High",
                    DatePublished = new DateTime(2026, 1, 3)
                }
            );
        }
    }
}
