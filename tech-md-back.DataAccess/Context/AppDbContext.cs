using Microsoft.EntityFrameworkCore;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;

namespace tech_md_back.DataAccess.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<TestResult> TestResults { get; set; }
        public DbSet<SavedSnippet> SavedSnippets { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Company>().Property(c => c.Name).IsRequired();
            modelBuilder.Entity<Company>().Property(c => c.Location).IsRequired();

            modelBuilder.Entity<Job>().Property(j => j.Type).HasConversion<string>();
            modelBuilder.Entity<Job>().HasOne(j => j.Company).WithMany(c => c.Jobs).HasForeignKey(j => j.CompanyId);
            modelBuilder.Entity<Job>().Property(j => j.SalaryMin).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Job>().Property(j => j.SalaryMax).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Job>().Property(j => j.Requirements).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<Job>().Property(j => j.Benefits).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<Job>().Property(j => j.TechStack).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<Job>().Property(j => j.TestTaskType).HasConversion<string>();
            modelBuilder.Entity<Job>().Property(j => j.TestTaskDifficulty).HasConversion<string>();

            modelBuilder.Entity<TaskEntity>().Property(t => t.Difficulty).HasConversion<string>();
            modelBuilder.Entity<TaskEntity>().Property(t => t.Tags).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<TaskEntity>().Property(t => t.Examples).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<TaskEntity>().Property(t => t.Constraints).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<TaskEntity>().Property(t => t.DefaultCode).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<TaskEntity>().Property(t => t.TestCases).HasColumnType("nvarchar(max)");

            modelBuilder.Entity<Application>().Property(a => a.Status).HasConversion<string>();
            modelBuilder.Entity<Application>().HasOne(a => a.User).WithMany(u => u.Applications).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Application>().HasOne(a => a.Job).WithMany(j => j.Applications).HasForeignKey(a => a.JobId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Conversation>().HasOne(c => c.User).WithMany(u => u.Conversations).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Conversation>().HasMany(c => c.Messages).WithOne(m => m.Conversation).HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Message>().HasOne(m => m.Sender).WithMany(u => u.Messages).HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TestResult>().HasOne(t => t.User).WithMany(u => u.TestResults).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TestResult>().HasOne(t => t.Task).WithMany(t => t.TestResults).HasForeignKey(t => t.TaskId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SavedSnippet>().HasOne(s => s.User).WithMany(u => u.SavedSnippets).HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActivityLog>().Property(a => a.Type).HasConversion<string>();
            modelBuilder.Entity<ActivityLog>().HasOne(a => a.User).WithMany(u => u.ActivityLogs).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notification>().HasOne(n => n.User).WithMany(u => u.Notifications).HasForeignKey(n => n.UserId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PasswordResetToken>()
                .HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PasswordResetToken>().HasIndex(p => p.TokenHash).IsUnique();
        }
    }
}
