using GashtakUz.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace GashtakUz.Infrastructure.DataBase
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Meeting> Meetings { get; set; }
        public DbSet<Penalty> Penalties { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<PenaltyRule> PenaltyRules { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }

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

                    entity.Property(x => x.Status)
                    .HasColumnName("STATUS")
                    .HasConversion<string>();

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

                entity.Property(x => x.Status)
                .HasColumnName("STATUS")
                .HasConversion<string>();

                entity.HasMany(x => x.GroupMembers)
                .WithOne(x => x.Role)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Group>(entity =>
            {
                entity.ToTable("SYS_GROUP");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.Name)
                .HasColumnName("NAME")
                .HasMaxLength(100);

                entity.Property(x => x.Description)
                .HasColumnName("DESCRIPTION")
                .HasMaxLength(500)
                .IsRequired(false);

                entity.Property(x => x.Image)
                .HasColumnName("IMAGE")
                .IsRequired(false);

                entity.Property(x => x.Status)
                .HasColumnName("STATUS")
                .HasConversion<string>();

                entity.HasMany(x => x.GroupMembers)
                .WithOne(x => x.Group)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.Meetings)
                .WithOne(x => x.Group)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.PenaltyRules)
                .WithOne(x => x.Group)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Penalty>(entity =>
            {
                entity.ToTable("SYS_PENALTY");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.Amount)
                .HasColumnName("AMOUNT")
                .HasColumnType("decimal(18,2)");

                entity.Property(x => x.IsPaid)
                .HasColumnName("IS_PAID");

                entity.Property(x => x.PaidDate)
                .HasColumnName("PAID_DATE");

                entity.Property(x => x.Reason)
                .HasConversion<string>()
                .HasMaxLength(50);

                entity.Property(x => x.Status)
                .HasColumnName("STATUS")
                .HasConversion<string>();

                entity.HasOne(x => x.Attendance)
                    .WithOne()
                    .HasForeignKey<Penalty>(x => x.AttendanceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Meeting>(entity =>
            {
                entity.ToTable("SYS_MEETING");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.Title)
                .HasColumnName("TITLE")
                .IsRequired(false);

                entity.Property(x => x.ScheduledDate)
                .HasColumnName("SCHEDULED_DATE");

                entity.Property(x => x.MeetingStatus)
                .HasColumnName("MEETING_STATUS")
                .HasConversion<string>();

                entity.Property(x => x.GroupId)
                .HasColumnName("GROUP_ID");

                entity.Property(x => x.Status)
                .HasColumnName("STATUS")
                .HasConversion<string>();

                entity.HasOne(x => x.Group)
                .WithMany(x => x.Meetings)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(x => x.Attendances)
                .WithOne(x => x.Meeting)
                .HasForeignKey(x => x.MeetingId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.ToTable("SYS_ATTENDANCE");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.MeetingId)
                .HasColumnName("MEETING_ID");

                entity.Property(x => x.GroupMemberId)
                .HasColumnName("GROUP_MEMBER_ID");

                entity.Property(x => x.AttendanceStatus)
                .HasConversion<string>();

                entity.Property(x => x.ArrivalTime)
                .HasColumnName("ARRIVAL_TIME");

                entity.Property(x => x.Note)
                .HasColumnName("NOTE")
                .IsRequired(false);

                entity.Property(x => x.Status)
                .HasColumnName("STATUS")
                .HasConversion<string>();

                entity.HasOne(x => x.Meeting)
                .WithMany(x => x.Attendances)
                .HasForeignKey(x => x.MeetingId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.GroupMember)
                .WithMany(x => x.Attendances)
                .HasForeignKey(x => x.GroupMemberId)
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
                .HasColumnName("ABSENCE_FINE")
                .IsUnicode(true);

                entity.Property(x => x.LateFine)
                .HasColumnName("LATE_FINE")
                .IsUnicode(true);

                entity.Property(x => x.Status)
                 .HasColumnName("STATUS")
                 .HasConversion<string>();

                entity.Property(x => x.GracePeriodMinutes)
                .HasColumnName("GRACE_PERIOD_MINUTES");

                entity.HasOne(x => x.Group)
                .WithMany(x => x.PenaltyRules)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<GroupMember>(entity =>
            {
                entity.ToTable("SYS_GROUP_MEMBER");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                .HasColumnName("ID")
                .ValueGeneratedOnAdd();

                entity.Property(x => x.UserId)
                .HasColumnName("USER_ID");

                entity.Property(x => x.GroupId)
                .HasColumnName("GROUP_ID");

                entity.Property(x => x.RoleId)
                .HasColumnName("ROLE_ID");

                entity.Property(x => x.JoinedAt)
                .HasColumnName("JOINED_AT");

                entity.Property(x => x.Status)
                .HasColumnName("STATUS")
                .HasConversion<string>();

                entity.HasOne(x => x.User)
                .WithMany(x => x.GroupMembers)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Group)
                .WithMany(x => x.GroupMembers)
                .HasForeignKey(x => x.GroupId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Role)
                .WithMany(x => x.GroupMembers)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
























































































