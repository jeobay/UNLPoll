using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Xml.Linq;
using UNLPoll.Models;
using static UNLPoll.Models.DepartmentEnum;

namespace UNLPoll.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Poll> Polls { get; set; }
        public DbSet<PollLink> PollLinks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite keys for Answer and Comment (they have no single Id in your signatures)
            modelBuilder.Entity<Answer>().HasKey(a => new { a.Year, a.EmployeeId, a.QuestionId });
            modelBuilder.Entity<Comment>().HasKey(c => new { c.Year, c.EmployeeId });
            modelBuilder.Entity<Poll>().HasKey(p => new { p.Year, p.DepartmentId, p.QuestionId });

            // Convert enum-backed keys to int storage if the Department/Employee use enums
            modelBuilder.Entity<Department>().Property(d => d.Id).HasConversion<int>();
            modelBuilder.Entity<Employee>().Property(e => e.DepartmentId).HasConversion<int>();
            modelBuilder.Entity<Poll>().Property(p => p.DepartmentId).HasConversion<int>();

            // Configure relationships (ensure FK names match your attributes)
            modelBuilder.Entity<Employee>()
                        .HasOne(e => e.Department)
                        .WithMany()
                        .HasForeignKey(e => e.DepartmentId);

            modelBuilder.Entity<Answer>()
                        .HasOne(a => a.Employee)
                        .WithMany()
                        .HasForeignKey(a => a.EmployeeId);

            modelBuilder.Entity<Answer>()
                        .HasOne(a => a.Question)
                        .WithMany()
                        .HasForeignKey(a => a.QuestionId);

            modelBuilder.Entity<Comment>()
                        .HasOne(c => c.Employee)
                        .WithMany()
                        .HasForeignKey(c => c.EmployeeId);

            modelBuilder.Entity<Poll>()
                        .HasOne(p => p.Department)
                        .WithMany()
                        .HasForeignKey(p => p.DepartmentId);

            modelBuilder.Entity<Poll>()
                        .HasOne(p => p.Question)
                        .WithMany()
                        .HasForeignKey(p => p.QuestionId);

            // --- Seed data ---
            // For properties that use a value conversion to int (enum-backed keys), provide the provider value (int).
            modelBuilder.Entity<Department>().HasData(
                    new { Id = DEPT.Admin, Name = "Administration" },
                    new { Id = DEPT.HR, Name = "Human Resources" },
                    new { Id = DEPT.IT, Name = "Information Technology" },
                    new { Id = DEPT.Sales, Name = "Sales" }
                );

            modelBuilder.Entity<Employee>().HasData(
                new { Id = 1, DepartmentId = DEPT.IT, Name = "Bob Tech", Email = "bob.tech@unl.edu" },
                new { Id = 2, DepartmentId = DEPT.HR, Name = "Carol HR", Email = "carol.hr@unl.edu" },
                new { Id = 3, DepartmentId = DEPT.Sales, Name = "Dave Sales", Email = "dave.sales@unl.edu" }
            );

            modelBuilder.Entity<Question>().HasData(
                new Question { Id = 1, Text = "General Question #1?" },
                new Question { Id = 2, Text = "General Question #2?" },
                new Question { Id = 3, Text = "General Question #3?" },
                new Question { Id = 4, Text = "IT Question #1?" },
                new Question { Id = 5, Text = "IT Question #2?" },
                new Question { Id = 6, Text = "HR Question #1?" },
                new Question { Id = 7, Text = "HR Question #2?" },
                new Question { Id = 8, Text = "Sales Question #1?" },
                new Question { Id = 9, Text = "Sales Question #2?" },
                new Question { Id = 10, Text = "General Question #4?" },
                new Question { Id = 11, Text = "IT Question #3?" },
                new Question { Id = 12, Text = "IT Question #4?" },
                new Question { Id = 13, Text = "HR Question #3?" },
                new Question { Id = 14, Text = "Sales Question #3?" }
            );

            modelBuilder.Entity<Poll>().HasData(
                // Year, DepartmentId, QuestionId
                new { Year = 2025, DepartmentId = DEPT.Admin, QuestionId = 1 },
                new { Year = 2025, DepartmentId = DEPT.Admin, QuestionId = 2 },
                new { Year = 2025, DepartmentId = DEPT.Admin, QuestionId = 3 },
                new { Year = 2025, DepartmentId = DEPT.IT, QuestionId = 4 },
                new { Year = 2025, DepartmentId = DEPT.IT, QuestionId = 5 },
                new { Year = 2025, DepartmentId = DEPT.HR, QuestionId = 6 },
                new { Year = 2025, DepartmentId = DEPT.HR, QuestionId = 7 },
                new { Year = 2025, DepartmentId = DEPT.Sales, QuestionId = 8 },
                new { Year = 2025, DepartmentId = DEPT.Sales, QuestionId = 9 },
                new { Year = 2026, DepartmentId = DEPT.Admin, QuestionId = 1 },
                new { Year = 2026, DepartmentId = DEPT.Admin, QuestionId = 2 },
                new { Year = 2026, DepartmentId = DEPT.Admin, QuestionId = 3 },
                new { Year = 2026, DepartmentId = DEPT.Admin, QuestionId = 10 },
                new { Year = 2026, DepartmentId = DEPT.IT, QuestionId = 5 },
                new { Year = 2026, DepartmentId = DEPT.IT, QuestionId = 11 },
                new { Year = 2026, DepartmentId = DEPT.IT, QuestionId = 12 },
                new { Year = 2026, DepartmentId = DEPT.HR, QuestionId = 6 },
                new { Year = 2026, DepartmentId = DEPT.HR, QuestionId = 7 },
                new { Year = 2026, DepartmentId = DEPT.HR, QuestionId = 13 },
                new { Year = 2026, DepartmentId = DEPT.Sales, QuestionId = 14 }
            );


        }
    }
}
