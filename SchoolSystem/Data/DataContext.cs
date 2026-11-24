using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data
{
    public class DataContext : IdentityDbContext<User>
    {
        public DbSet<Course> Courses { get; set; }

        public DbSet<Subject> Subjects { get; set; }

        public DbSet<CourseSubject> CourseSubjects { get; set; }

        public DbSet<Class> Classes { get; set; }

        public DbSet<ClassSubject> ClassSubjects { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Grade> Grades { get; set; }


        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.Name)
                .IsUnique();

            modelBuilder.Entity<Class>(entity =>
            {
                entity.HasIndex(c => c.Name)
                .IsUnique();

                entity.HasOne(c => c.Course)
                    .WithMany(c => c.Classes)
                    .HasForeignKey(c => c.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CourseSubject>(entity =>
            {
                entity.HasIndex(cs => new { cs.CourseId, cs.SubjectId })
                    .IsUnique();

                entity.HasOne(cs => cs.Course)
                    .WithMany(c => c.CourseSubjects)
                    .HasForeignKey(cs => cs.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cs => cs.Subject)
                    .WithMany(s => s.CourseSubjects)
                    .HasForeignKey(cs => cs.SubjectId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ClassSubject>(entity =>
            {
                entity.HasIndex(cs => new { cs.ClassId, cs.SubjectId })
                    .IsUnique();

                entity.HasOne(cs => cs.Class)
                    .WithMany(c => c.ClassSubjects)
                    .HasForeignKey(cs => cs.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cs => cs.Subject)
                    .WithMany(s => s.ClassSubjects)
                    .HasForeignKey(cs => cs.SubjectId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasIndex(s => s.UserId)
                    .IsUnique();

                entity.HasOne(s => s.User)
                    .WithOne()
                    .HasForeignKey<Student>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(s => s.Class)
                    .WithMany(c => c.Students)
                    .HasForeignKey(s => s.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Grade>(entity =>
            {
                entity.Property(g => g.Value)
                    .HasPrecision(4, 2);

                entity.HasOne(g => g.Student)
                    .WithMany(s => s.Grades)
                    .HasForeignKey(g => g.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(g => g.ClassSubject)
                    .WithMany(cs => cs.Grades)
                    .HasForeignKey(g => g.ClassSubjectId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
