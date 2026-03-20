using Microsoft.EntityFrameworkCore;

namespace JackPoint.Models
{
    public class JackPointDbContext(DbContextOptions<JackPointDbContext> options)
            : DbContext(options)
    {
        public DbSet<Runner> Runners => Set<Runner>();
        public DbSet<FeedMessage> FeedMessages => Set<FeedMessage>();
        public DbSet<LoreTopic> LoreTopics => Set<LoreTopic>();
        public DbSet<LoreComment> LoreComments => Set<LoreComment>();
        public DbSet<Session> Sessions => Set<Session>();

        protected override void OnModelCreating(ModelBuilder model)
        {
            // ── Runner ────────────────────────────────────────────────────────
            model.Entity<Runner>(e =>
            {
                e.HasIndex(r => r.Handle).IsUnique();
                e.Property(r => r.Role).HasDefaultValue("runner");
                e.Property(r => r.IsActive).HasDefaultValue(true);
                e.Property(r => r.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            });

            // ── FeedMessage ───────────────────────────────────────────────────
            model.Entity<FeedMessage>(e =>
            {
                e.HasIndex(f => f.PostedAt).HasFilter("[IsDeleted] = 0");
                e.Property(f => f.IsDeleted).HasDefaultValue(false);
                e.Property(f => f.PostedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                e.HasOne(f => f.Runner)
                 .WithMany(r => r.FeedMessages)
                 .HasForeignKey(f => f.RunnerHandle)
                 .HasPrincipalKey(r => r.Handle)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            // ── LoreTopic ─────────────────────────────────────────────────────
            model.Entity<LoreTopic>(e =>
            {
                e.HasIndex(l => l.Tag).HasFilter("[IsVisible] = 1");
                e.Property(l => l.IsVisible).HasDefaultValue(true);
                e.Property(l => l.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                e.HasOne(l => l.PushedBy)
                 .WithMany(r => r.LoreTopics)
                 .HasForeignKey(l => l.PushedByHandle)
                 .HasPrincipalKey(r => r.Handle)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            // ── LoreComment ───────────────────────────────────────────────────
            model.Entity<LoreComment>(e =>
            {
                e.HasIndex(c => new { c.LoreTopicId, c.PostedAt }).HasFilter("[IsDeleted] = 0");
                e.Property(c => c.IsDeleted).HasDefaultValue(false);
                e.Property(c => c.PostedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                e.HasOne(c => c.LoreTopic)
                 .WithMany(l => l.Comments)
                 .HasForeignKey(c => c.LoreTopicId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(c => c.Runner)
                 .WithMany(r => r.LoreComments)
                 .HasForeignKey(c => c.RunnerHandle)
                 .HasPrincipalKey(r => r.Handle)
                 .OnDelete(DeleteBehavior.NoAction);
            });

            // ── Session ───────────────────────────────────────────────────────
            model.Entity<Session>(e =>
            {
                e.HasIndex(s => s.Token).IsUnique();
                e.HasIndex(s => s.Token).HasFilter("[IsRevoked] = 0");
                e.Property(s => s.IsRevoked).HasDefaultValue(false);
                e.Property(s => s.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

                e.HasOne(s => s.Runner)
                 .WithMany(r => r.Sessions)
                 .HasForeignKey(s => s.RunnerHandle)
                 .HasPrincipalKey(r => r.Handle)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
