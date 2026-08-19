using GashtakUz.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace GashtakUz.Infrastructure.DataBase
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<PenaltyRule> PenaltyRules { get; set; }
        public DbSet<Penalty> Penalties { get; set; }
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
                {
                    entity.ToTable("SYS_USER");

                    entity.HasKey(x => x.Id);

                    entity.Property(x => x.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedOnAdd();

                    entity.Property(x => x.UserName)
                    .HasColumnName("USER_NAME")
                    .HasMaxLength(100)
                    .IsUnicode(true)
                    .IsRequired();
                    entity.HasAlternateKey(x => x.UserName);

                    entity.Property(x => x.Password)
                    .HasColumnName("PASSWORD")
                    .HasMaxLength(500)
                    .IsUnicode(true)
                    .IsRequired();

                    entity.Property(x => x.FullName)
                    .HasColumnName("FULL_NAME")
                    .HasMaxLength(500)
                    .IsUnicode(true)
                    .IsRequired();
                    entity.HasAlternateKey(x => x.FullName);

                    entity.Property(x => x.ShortName)
                    .HasColumnName("SHORT_NAME")
                    .HasMaxLength(300)
                    .IsUnicode(true);

                    entity.Property(x => x.PhoneNumber)
                    .HasColumnName("PHONE_NUMBER")
                    .HasMaxLength(9)
                    .IsRequired();
                    entity.HasAlternateKey(x => x.PhoneNumber);

                    entity.Property(x => x.Email)
                    .HasColumnName("EMAIL")
                    .HasMaxLength(100)
                    .IsRequired();
                    entity.HasAlternateKey(x => x.Email);

                    entity.Property(x => x.ProfileImage)
                    .HasColumnName("PROFILE_IMAGE");

                    entity.HasMany(x => x.GroupMembers)
                    .WithOne(x => x.User)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("SYS_ROLE");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.Name)
                .HasColumnName("NAME")
                .HasMaxLength(100)
                .IsUnicode(true)
                .IsRequired();
                entity.HasAlternateKey(x => x.Name);

                entity.Property(x => x.Description)
                .HasColumnName("DESCRIPTION")
                .HasMaxLength(500)
                .IsUnicode(true)
                .IsRequired(false);

                entity.HasMany(x => x.GroupMembers)
                .WithOne(x => x.Role)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PenaltyRule>(entity =>
            {
                entity.ToTable("SYS_PENALTY_RULE");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.AbsenceFine)
                .HasColumnName("ABSENCE_FINE");

                entity.Property(x => x.LateFine)
                .HasColumnName("LATE_FINE");

                entity.Property(x => x.GracePeriodMinutes)
                .HasColumnName("GRACE_PERIOD_MINUTES");

                entity.HasOne(x => x.Group)
                .WithMany(x => x.PenaltyRules)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
























































































