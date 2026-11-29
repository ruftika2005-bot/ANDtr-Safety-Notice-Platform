using Microsoft.EntityFrameworkCore;
using ANDtr_Safety_Notice_Platform.Models;

namespace ANDtr_Safety_Notice_Platform.Data
{
    public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public ApplicationDbContext(
           Microsoft.EntityFrameworkCore.DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Existing customer login and signup
        public Microsoft.EntityFrameworkCore.DbSet<User> Users => Set<User>();
        // US06 - Medical device notices
        public Microsoft.EntityFrameworkCore.DbSet<Notice> Notices => Set<Notice>();

        public Microsoft.EntityFrameworkCore.DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();

        public Microsoft.EntityFrameworkCore.DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();

        public Microsoft.EntityFrameworkCore.DbSet<Review> Reviews => Set<Review>();

        public Microsoft.EntityFrameworkCore.DbSet<ReviewGroup> ReviewGroups => Set<ReviewGroup>();

        public Microsoft.EntityFrameworkCore.DbSet<ReviewNotice> ReviewNotices => Set<ReviewNotice>();

        public Microsoft.EntityFrameworkCore.DbSet<SharedFinding> SharedFindings => Set<SharedFinding>();

        public Microsoft.EntityFrameworkCore.DbSet<SharedNotice> SharedNotices => Set<SharedNotice>();

        public Microsoft.EntityFrameworkCore.DbSet<Comment> Comments => Set<Comment>();

        public Microsoft.EntityFrameworkCore.DbSet<SearchSynonym> SearchSynonyms => Set<SearchSynonym>();
        protected override void OnModelCreating(
            Microsoft.EntityFrameworkCore.ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
    .Property(u => u.Email)
    .HasMaxLength(256)
    .UseCollation("Latin1_General_100_CI_AS");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Primary keys
            modelBuilder.Entity<Notice>()
                    .HasKey(n => n.Notice_ID);

            modelBuilder.Entity<Manufacturer>()
                    .HasKey(m => m.Manufacturer_ID);

            modelBuilder.Entity<EquipmentType>()
                    .HasKey(e => e.EquipmentType_ID);

            // Manufacturer -> Notices
            modelBuilder.Entity<Notice>()
                    .HasOne(n => n.ManufacturerDetails)
                    .WithMany(m => m.Notices)
                    .HasForeignKey(n => n.Manufacturer_ID)
                    .OnDelete(DeleteBehavior.Restrict);

            // EquipmentType -> Notices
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

            // Review -> Employee
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Employee)
                .WithMany()
                .HasForeignKey(r => r.Employee_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // ReviewGroup -> Review
            modelBuilder.Entity<ReviewGroup>()
                .HasOne(g => g.Review)
                .WithMany()
                .HasForeignKey(g => g.Review_ID)
                .OnDelete(DeleteBehavior.Cascade);

            // ReviewNotice -> Review
            modelBuilder.Entity<ReviewNotice>()
                .HasOne(rn => rn.Review)
                .WithMany()
                .HasForeignKey(rn => rn.Review_ID)
                .OnDelete(DeleteBehavior.Cascade);

            // ReviewNotice -> Notice
            modelBuilder.Entity<ReviewNotice>()
                .HasOne(rn => rn.Notice)
                .WithMany()
                .HasForeignKey(rn => rn.Notice_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // ReviewNotice -> ReviewGroup
            modelBuilder.Entity<ReviewNotice>()
                .HasOne(rn => rn.ReviewGroup)
                .WithMany()
                .HasForeignKey(rn => rn.Group_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // SharedFinding -> Review
            modelBuilder.Entity<SharedFinding>()
                .HasOne(sf => sf.Review)
                .WithMany()
                .HasForeignKey(sf => sf.Review_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // SharedFinding -> Customer
            modelBuilder.Entity<SharedFinding>()
                .HasOne(sf => sf.Customer)
                .WithMany()
                .HasForeignKey(sf => sf.Customer_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // SharedFinding -> Employee
            modelBuilder.Entity<SharedFinding>()
                .HasOne(sf => sf.SharedByUser)
                .WithMany()
                .HasForeignKey(sf => sf.Shared_By_User_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // SharedNotice composite primary key
            modelBuilder.Entity<SharedNotice>()
                .HasKey(sn => new
                {
                    sn.Shared_Finding_ID,
                    sn.Review_Notice_ID
                });

            // SharedNotice -> SharedFinding
            modelBuilder.Entity<SharedNotice>()
                .HasOne(sn => sn.SharedFinding)
                .WithMany()
                .HasForeignKey(sn => sn.Shared_Finding_ID)
                .OnDelete(DeleteBehavior.Cascade);

            // SharedNotice -> ReviewNotice
            modelBuilder.Entity<SharedNotice>()
                .HasOne(sn => sn.ReviewNotice)
                .WithMany()
                .HasForeignKey(sn => sn.Review_Notice_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment -> SharedFinding
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.SharedFinding)
                .WithMany()
                .HasForeignKey(c => c.Shared_Finding_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment -> User
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.User_ID)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment -> Employee who replied
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.RepliedByUser)
                .WithMany()
                .HasForeignKey(c => c.Replied_By)
                .OnDelete(DeleteBehavior.Restrict);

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

            // Sample notices for US06 testing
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