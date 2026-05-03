using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class ProgressService
    {
        private readonly ApplicationDbContext _context;

        public ProgressService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task MarkLessonCompletedAsync(int userId, int lessonId)
        {
            if (userId <= 0)
                throw new UnauthorizedAccessException("Пользователь не найден.");

            if (lessonId <= 0)
                throw new InvalidOperationException("Некорректный урок.");

            var lessonExists = await _context.Lessons.AnyAsync(l => l.Id == lessonId);
            if (!lessonExists)
                throw new InvalidOperationException("Урок не найден.");

            var alreadyCompleted = await _context.CompletedLessons
                .AnyAsync(x => x.UserId == userId && x.LessonId == lessonId);

            if (alreadyCompleted)
                return;

            var completedLesson = new CompletedLesson
            {
                UserId = userId,
                LessonId = lessonId,
                CompletedAt = DateTime.Now
            };

            _context.CompletedLessons.Add(completedLesson);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsLessonCompletedAsync(int userId, int lessonId)
        {
            return await _context.CompletedLessons
                .AnyAsync(x => x.UserId == userId && x.LessonId == lessonId);
        }

        public async Task<List<CompletedLesson>> GetCompletedLessonsByUserIdAsync(int userId)
        {
            return await _context.CompletedLessons
                .Include(x => x.Lesson)
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CompletedAt)
                .ToListAsync();
        }

        public async Task<int> GetCompletedLessonsCountAsync(int userId)
        {
            return await _context.CompletedLessons
                .CountAsync(x => x.UserId == userId);
        }

        public async Task<int> GetOverallLessonProgressPercentAsync(int userId)
        {
            var totalLessons = await _context.Lessons.CountAsync();
            if (totalLessons == 0)
                return 0;

            var completedLessons = await _context.CompletedLessons
                .Where(x => x.UserId == userId)
                .Select(x => x.LessonId)
                .Distinct()
                .CountAsync();

            return (int)Math.Round((double)completedLessons * 100 / totalLessons);
        }
    }
}