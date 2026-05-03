using System.ComponentModel.DataAnnotations;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class LessonService
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentUserService _currentUserService;

        public LessonService(ApplicationDbContext context, CurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<List<Lesson>> GetAllAsync()
        {
            return await _context.Lessons
                .OrderBy(l => l.Id)
                .ToListAsync();
        }

        public async Task<Lesson?> GetByIdAsync(int id)
        {
            return await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task AddAsync(Lesson lesson)
        {
            await EnsureTeacherAsync();

            if (lesson == null)
                throw new ValidationException("Урок не был передан.");

            lesson.Title = lesson.Title?.Trim() ?? string.Empty;
            lesson.Description = lesson.Description?.Trim() ?? string.Empty;
            lesson.Content = lesson.Content?.Trim() ?? string.Empty;

            ModelValidationHelper.ValidateAndThrow(lesson);

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Lesson updatedLesson)
        {
            await EnsureTeacherAsync();

            if (updatedLesson == null)
                throw new ValidationException("Урок не был передан.");

            updatedLesson.Title = updatedLesson.Title?.Trim() ?? string.Empty;
            updatedLesson.Description = updatedLesson.Description?.Trim() ?? string.Empty;
            updatedLesson.Content = updatedLesson.Content?.Trim() ?? string.Empty;

            ModelValidationHelper.ValidateAndThrow(updatedLesson);

            var existingLesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == updatedLesson.Id);
            if (existingLesson == null)
                throw new ValidationException("Урок не найден.");

            existingLesson.Title = updatedLesson.Title;
            existingLesson.Description = updatedLesson.Description;
            existingLesson.Content = updatedLesson.Content;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await EnsureTeacherAsync();

            var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);
            if (lesson == null)
                throw new ValidationException("Урок не найден.");

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
        }

        private async Task EnsureTeacherAsync()
        {
            var currentUser = _currentUserService.CurrentUser;

            if (currentUser == null)
                throw new UnauthorizedAccessException("Сначала выполните вход.");

            var dbUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == currentUser.Id);

            if (dbUser == null)
                throw new UnauthorizedAccessException("Пользователь не найден. Выполните вход заново.");

            if (dbUser.Role != UserRole.Teacher)
                throw new UnauthorizedAccessException("Это действие доступно только преподавателю.");
        }
    }
}