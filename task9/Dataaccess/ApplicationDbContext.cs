using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using task9.models;


namespace task9.Dataaccess
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<StudentCourse> StudentCourses  { get; set; }
        public DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; initial catalog = EfProject537;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                        .Property("Name")
                        .HasMaxLength(100)
                        .IsUnicode(false);

            modelBuilder.Entity<Student>()
                        .Property(s => s.PhoneNumber)
                        .HasMaxLength(10)
                        .IsUnicode(false);

            modelBuilder.Entity<Course>()
                        .Property(s => s.Name)
                        .HasMaxLength(80)
                        .IsUnicode(true);

            modelBuilder.Entity<Course>()
                        .Property(s => s.Description)
                        .HasMaxLength(200)
                        .IsUnicode(true);

            modelBuilder.Entity<Student>()
                        .Property(s => s.RegisteredOn)
                        .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Resource>()
                        .Property(d => d.Name)
                        .HasMaxLength(50)
                        .IsUnicode(true);
            modelBuilder.Entity<Resource>()
                        .Property(d => d.Url)

                        .IsUnicode(false);

            modelBuilder.Entity<Resource>()
                .Property(r => r.ResourceType)
                .HasConversion<string>();

            modelBuilder.Entity<HomeworkSubmission>()
                .Property(h => h.Content)
                .IsUnicode(false);
        

            modelBuilder.Entity<HomeworkSubmission>()
                .Property(h => h.ContentTypes)
                .HasConversion<string>();
        }
    }
}
