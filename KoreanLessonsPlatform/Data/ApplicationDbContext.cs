using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lesson> Lessons => Set<Lesson>();
        public DbSet<Word> Words => Set<Word>();
        public DbSet<User> Users => Set<User>();

        public DbSet<Test> Tests => Set<Test>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();

        public DbSet<TestResult> TestResults => Set<TestResult>();
        public DbSet<CompletedLesson> CompletedLessons => Set<CompletedLesson>();

        public DbSet<ConsultationRequest> ConsultationRequests => Set<ConsultationRequest>();
        public DbSet<Material> Materials => Set<Material>();
    }
}