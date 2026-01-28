using Microsoft.EntityFrameworkCore;
using ScheduleAPI.Modal;

namespace ScheduleAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> TaskItem { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<UsersTasks> UsersTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar o mapeamento da tabela
            modelBuilder.Entity<TaskItem>()
                .HasKey(o => o.Id)
                .HasName("PK_TaskItem");

            modelBuilder.Entity<TaskItem>()
                .ToTable("TaskItem");


            modelBuilder.Entity<User>()
                .HasKey(o => o.Id)
                .HasName("PK_User");

            modelBuilder.Entity<User>()
                .ToTable("User");

            modelBuilder.Entity<UsersTasks>()
                .HasKey(o => new { o.IdUser, o.IdTask })
                .HasName("PK_UsersTasks");

            modelBuilder.Entity<UsersTasks>()
                .ToTable("UsersTasks");

            modelBuilder.Entity<UsersTasks>()
                .HasOne(ut => ut.User)
                .WithMany(u => u.UsersTasks)
                .HasForeignKey(ut => ut.IdUser)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsersTasks>()
                .HasOne(ut => ut.Task)
                .WithMany(t => t.UsersTasks)
                .HasForeignKey(ut => ut.IdTask)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}