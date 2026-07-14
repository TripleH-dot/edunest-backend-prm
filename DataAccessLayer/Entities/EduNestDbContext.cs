using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Entities
{
    public class EduNestDbContext : DbContext
    {
        public EduNestDbContext(DbContextOptions<EduNestDbContext> options) : base(options) { }

        // ── Identity ──────────────────────────────────────────────────────────
        public DbSet<User> Users { get; set; }
        public DbSet<Tutor> Tutors { get; set; }
        public DbSet<Student> Students { get; set; }

        // ── Subject & Availability ────────────────────────────────────────────
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<TutorSubject> TutorSubjects { get; set; }
        public DbSet<Availability> Availabilities { get; set; }

        // ── Booking & Payment ─────────────────────────────────────────────────
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // ── Lesson & Tracking ─────────────────────────────────────────────────
        public DbSet<Lesson> Lessons { get; set; }

        // ── Learning Content ──────────────────────────────────────────────────
        public DbSet<MaterialSection> MaterialSections { get; set; }
        public DbSet<Material> Materials { get; set; }

        // ── Chat ──────────────────────────────────────────────────────────────
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationUser> ConversationUsers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Composite PKs ─────────────────────────────────────────────────
            modelBuilder.Entity<TutorSubject>()
                .HasKey(ts => new { ts.SubjectId, ts.TutorId });

            modelBuilder.Entity<ConversationUser>()
                .HasKey(cu => new { cu.ConversationId, cu.UserId });

            // ── User → Tutor / Student (1:1) ─────────────────────────────────
            modelBuilder.Entity<Tutor>()
                .HasOne(t => t.User)
                .WithOne(u => u.Tutor)
                .HasForeignKey<Tutor>(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── TutorSubject ──────────────────────────────────────────────────
            modelBuilder.Entity<TutorSubject>()
                .HasOne(ts => ts.Tutor)
                .WithMany(t => t.TutorSubjects)
                .HasForeignKey(ts => ts.TutorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TutorSubject>()
                .HasOne(ts => ts.Subject)
                .WithMany(s => s.TutorSubjects)
                .HasForeignKey(ts => ts.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Availability ──────────────────────────────────────────────────
            modelBuilder.Entity<Availability>()
                .HasOne(a => a.Tutor)
                .WithMany(t => t.Availabilities)
                .HasForeignKey(a => a.TutorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Availability>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Availabilities)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Availability>()
    .Property(a => a.StartTime)
    .HasColumnType("time without time zone");

            modelBuilder.Entity<Availability>()
                .Property(a => a.EndTime)
                .HasColumnType("time without time zone");

            // ── Booking ───────────────────────────────────────────────────────
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Availability)
                .WithMany(a => a.Bookings)
                .HasForeignKey(b => b.AvailabilityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Student)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Payment ───────────────────────────────────────────────────────
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Lesson ────────────────────────────────────────────────────────
            modelBuilder.Entity<Lesson>()
                .HasOne(l => l.Booking)
                .WithMany(b => b.Lessons)
                .HasForeignKey(l => l.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Material → Availability ───────────────────────────────────────
            modelBuilder.Entity<Material>()
                .HasOne(m => m.Availability)
                .WithMany(a => a.Materials)
                .HasForeignKey(m => m.AvailabilityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaterialSection>()
                .HasOne(s => s.Availability)
                .WithMany(a => a.MaterialSections)
                .HasForeignKey(s => s.AvailabilityId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Material>()
                .HasOne(m => m.Section)
                .WithMany(s => s.Materials)
                .HasForeignKey(m => m.MaterialSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            // ── Conversation ──────────────────────────────────────────────────
            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── ConversationUser ──────────────────────────────────────────────
            modelBuilder.Entity<ConversationUser>()
                .HasOne(cu => cu.Conversation)
                .WithMany(c => c.ConversationUsers)
                .HasForeignKey(cu => cu.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ConversationUser>()
                .HasOne(cu => cu.User)
                .WithMany(u => u.ConversationUsers)
                .HasForeignKey(cu => cu.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Message ───────────────────────────────────────────────────────
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.User)
                .WithMany(u => u.Messages)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Notification ─────────────────────────────────────────────────
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Booking)
                .WithMany(b => b.Notifications)
                .HasForeignKey(n => n.BookingId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Lesson)
                .WithMany(l => l.Notifications)
                .HasForeignKey(n => n.LessonId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Availability)
                .WithMany(a => a.Notifications)
                .HasForeignKey(n => n.AvailabilityId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Material)
                .WithMany(m => m.Notifications)
                .HasForeignKey(n => n.MaterialId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Payment)
                .WithMany(p => p.Notifications)
                .HasForeignKey(n => n.PaymentId)
                .OnDelete(DeleteBehavior.SetNull);

            // ── Indexes ───────────────────────────────────────────────────────
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.AvailabilityId, b.StudentId, b.Status });

            modelBuilder.Entity<Availability>()
                .HasIndex(a => new { a.TutorId, a.DayOfWeek });

            modelBuilder.Entity<Lesson>()
                .HasIndex(l => new { l.BookingId, l.ScheduleTime });

            modelBuilder.Entity<MaterialSection>()
                .HasIndex(s => new { s.AvailabilityId, s.DisplayOrder });

            modelBuilder.Entity<Material>()
                .HasIndex(m => new { m.AvailabilityId, m.MaterialSectionId, m.CreatedAt });

            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead, n.CreatedAt });

            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.Type, n.ReferenceKey });

            // ── PostgreSQL lowercase naming ───────────────────────────────────  ← ADD HERE
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Lowercase table names
                entity.SetTableName(entity.GetTableName()?.ToLower());

                // Lowercase column names
                foreach (var property in entity.GetProperties())
                    property.SetColumnName(property.GetColumnName().ToLower());

                // Lowercase key names
                foreach (var key in entity.GetKeys())
                    key.SetName(key.GetName()?.ToLower());

                // Lowercase foreign key names
                foreach (var fk in entity.GetForeignKeys())
                    fk.SetConstraintName(fk.GetConstraintName()?.ToLower());

                // Lowercase index names
                foreach (var index in entity.GetIndexes())
                    index.SetDatabaseName(index.GetDatabaseName()?.ToLower());
            }
        }
    }
}
