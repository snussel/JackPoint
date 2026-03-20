using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JackPoint.Models
{
    [Table("Runners")]
    public class Runner
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(32)]
        public string Handle { get; set; } = string.Empty;

        [Required, MaxLength(256)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(16)]
        public string Role { get; set; } = "runner";   // "runner" | "gm"

        [MaxLength(32)]
        public string? Race { get; set; }

        [MaxLength(32)]
        public string? Archetype { get; set; }

        [MaxLength(1024)]
        public string? Bio { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastSeenAt { get; set; }

        // Navigation
        public ICollection<FeedMessage> FeedMessages { get; set; } = [];
        public ICollection<LoreTopic> LoreTopics { get; set; } = [];
        public ICollection<LoreComment> LoreComments { get; set; } = [];
        public ICollection<Session> Sessions { get; set; } = [];
    }

    [Table("FeedMessages")]
    public class FeedMessage
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(32)]
        public string RunnerHandle { get; set; } = string.Empty;

        [Required, MaxLength(512)]
        public string Body { get; set; } = string.Empty;

        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;

        // Navigation
        [ForeignKey(nameof(RunnerHandle))]
        public Runner Runner { get; set; } = null!;
    }

    [Table("LoreTopics")]
    public class LoreTopic
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(128)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(32)]
        public string Tag { get; set; } = string.Empty;

        [Required]
        public string Body { get; set; } = string.Empty;

        [Required, MaxLength(32)]
        public string PushedByHandle { get; set; } = string.Empty;

        public bool IsVisible { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation
        [ForeignKey(nameof(PushedByHandle))]
        public Runner PushedBy { get; set; } = null!;

        public ICollection<LoreComment> Comments { get; set; } = [];
    }

    [Table("LoreComments")]
    public class LoreComment
    {
        [Key]
        public int Id { get; set; }

        public int LoreTopicId { get; set; }

        [Required, MaxLength(32)]
        public string RunnerHandle { get; set; } = string.Empty;

        [Required, MaxLength(512)]
        public string Body { get; set; } = string.Empty;

        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        public bool IsDeleted { get; set; } = false;

        // Navigation
        [ForeignKey(nameof(LoreTopicId))]
        public LoreTopic LoreTopic { get; set; } = null!;

        [ForeignKey(nameof(RunnerHandle))]
        public Runner Runner { get; set; } = null!;
    }

    [Table("Sessions")]
    public class Session
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(32)]
        public string RunnerHandle { get; set; } = string.Empty;

        [Required, MaxLength(128)]
        public string Token { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public bool IsRevoked { get; set; } = false;

        // Navigation
        [ForeignKey(nameof(RunnerHandle))]
        public Runner Runner { get; set; } = null!;
    }

}
