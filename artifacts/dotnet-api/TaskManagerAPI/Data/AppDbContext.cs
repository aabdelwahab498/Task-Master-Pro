using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── DbSets ────────────────────────────────────────────────────────────────
    public DbSet<AppUser> Users { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<TaskTag> TaskTags { get; set; }
    public DbSet<TaskComment> TaskComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureAppUser(modelBuilder);
        ConfigureTaskItem(modelBuilder);
        ConfigureTag(modelBuilder);
        ConfigureTaskTag(modelBuilder);
        ConfigureTaskComment(modelBuilder);
    }

    // ── AppUser ───────────────────────────────────────────────────────────────
    private static void ConfigureAppUser(ModelBuilder b)
    {
        b.Entity<AppUser>(e =>
        {
            e.HasKey(u => u.Id);

            e.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            e.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(200);

            e.Property(u => u.PasswordHash)
                .IsRequired();

            e.Property(u => u.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            // Unique index on Email — enforced at DB level
            e.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");

            // Index on Username for login/display lookups
            e.HasIndex(u => u.Username)
                .HasDatabaseName("IX_Users_Username");
        });
    }

    // ── TaskItem ──────────────────────────────────────────────────────────────
    private static void ConfigureTaskItem(ModelBuilder b)
    {
        // Enum → string converters for human-readable stored values
        var statusConverter = new EnumToStringConverter<TaskItemStatus>();
        var priorityConverter = new EnumToStringConverter<TaskPriority>();

        b.Entity<TaskItem>(e =>
        {
            e.HasKey(t => t.Id);

            e.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            e.Property(t => t.Description)
                .HasMaxLength(2000);

            // HasDefaultValue is intentionally omitted for enum properties.
            // Entity property initializers (= TaskItemStatus.Pending / = TaskPriority.Medium)
            // already ensure correct defaults on new instances. Using HasDefaultValue with
            // an EnumToStringConverter causes EF to misidentify the CLR default (Low = 0)
            // as "not set" and silently apply the DB default — see EF warning 20601.
            e.Property(t => t.Status)
                .IsRequired()
                .HasConversion(statusConverter)
                .HasMaxLength(20);

            e.Property(t => t.Priority)
                .IsRequired()
                .HasConversion(priorityConverter)
                .HasMaxLength(10);

            e.Property(t => t.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            e.Property(t => t.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            // ── Relationship: Task → AppUser (owner) ─────────────────────────
            e.HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Relationship: Task → Task (parent/subtask, self-referential) ─
            // Nullable FK: top-level tasks have ParentTaskId = null.
            // When a parent task is deleted its subtasks are also deleted.
            e.HasOne(t => t.ParentTask)
                .WithMany(t => t.SubTasks)
                .HasForeignKey(t => t.ParentTaskId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Performance indexes ───────────────────────────────────────────

            // Listing tasks by user is the most frequent query
            e.HasIndex(t => t.UserId)
                .HasDatabaseName("IX_Tasks_UserId");

            // Compound index for filtered task lists (user + status)
            e.HasIndex(t => new { t.UserId, t.Status })
                .HasDatabaseName("IX_Tasks_UserId_Status");

            // Overdue-task queries filter on DueDate
            e.HasIndex(t => t.DueDate)
                .HasDatabaseName("IX_Tasks_DueDate");

            // Subtask lookup
            e.HasIndex(t => t.ParentTaskId)
                .HasDatabaseName("IX_Tasks_ParentTaskId");
        });
    }

    // ── Tag ───────────────────────────────────────────────────────────────────
    private static void ConfigureTag(ModelBuilder b)
    {
        b.Entity<Tag>(e =>
        {
            e.HasKey(t => t.Id);

            e.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(50);

            // Hex color string, e.g. "#6366f1"
            e.Property(t => t.Color)
                .HasMaxLength(7);

            e.Property(t => t.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            // ── Relationship: Tag → AppUser (owner) ──────────────────────────
            e.HasOne(t => t.User)
                .WithMany(u => u.Tags)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique tag name per user (a user cannot have two tags named "Urgent")
            e.HasIndex(t => new { t.UserId, t.Name })
                .IsUnique()
                .HasDatabaseName("IX_Tags_UserId_Name_Unique");
        });
    }

    // ── TaskTag (explicit many-to-many join entity) ───────────────────────────
    private static void ConfigureTaskTag(ModelBuilder b)
    {
        b.Entity<TaskTag>(e =>
        {
            // Composite primary key — one row per (task, tag) pair
            e.HasKey(tt => new { tt.TaskId, tt.TagId });

            e.Property(tt => tt.AppliedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            // ── Relationship: TaskTag → TaskItem ─────────────────────────────
            e.HasOne(tt => tt.Task)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Relationship: TaskTag → Tag ───────────────────────────────────
            e.HasOne(tt => tt.Tag)
                .WithMany(t => t.TaskTags)
                .HasForeignKey(tt => tt.TagId)
                .OnDelete(DeleteBehavior.Cascade);

            // Index in reverse direction to support "find tasks for a tag"
            e.HasIndex(tt => tt.TagId)
                .HasDatabaseName("IX_TaskTags_TagId");
        });
    }

    // ── TaskComment ───────────────────────────────────────────────────────────
    private static void ConfigureTaskComment(ModelBuilder b)
    {
        b.Entity<TaskComment>(e =>
        {
            e.HasKey(c => c.Id);

            e.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(4000);

            e.Property(c => c.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("now()");

            e.Property(c => c.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            // ── Relationship: Comment → TaskItem ──────────────────────────────
            e.HasOne(c => c.Task)
                .WithMany(t => t.Comments)
                .HasForeignKey(c => c.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Relationship: Comment → AppUser (author) ──────────────────────
            // Restrict prevents accidental user deletion while comments exist.
            e.HasOne(c => c.Author)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Global query filter: soft-deleted comments are invisible by default.
            // Override per-query with .IgnoreQueryFilters() when needed.
            e.HasQueryFilter(c => !c.IsDeleted);

            // Index for fetching all comments on a task
            e.HasIndex(c => c.TaskId)
                .HasDatabaseName("IX_TaskComments_TaskId");

            // Index for fetching all comments by a user
            e.HasIndex(c => c.AuthorId)
                .HasDatabaseName("IX_TaskComments_AuthorId");
        });
    }
}
