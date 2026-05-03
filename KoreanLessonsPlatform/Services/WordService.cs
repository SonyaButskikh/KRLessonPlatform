using System.ComponentModel.DataAnnotations;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class WordService
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentUserService _currentUserService;

        public WordService(ApplicationDbContext context, CurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<List<Word>> GetAllAsync()
        {
            return await _context.Words
                .OrderBy(w => w.Id)
                .ToListAsync();
        }

        public async Task AddAsync(Word word)
        {
            await EnsureTeacherAsync();

            if (word == null)
                throw new ValidationException("Слово не было передано.");

            word.Korean = word.Korean?.Trim() ?? string.Empty;
            word.Translation = word.Translation?.Trim() ?? string.Empty;
            word.Example = string.IsNullOrWhiteSpace(word.Example) ? null : word.Example.Trim();

            ModelValidationHelper.ValidateAndThrow(word);

            _context.Words.Add(word);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Word updatedWord)
        {
            await EnsureTeacherAsync();

            if (updatedWord == null)
                throw new ValidationException("Слово не было передано.");

            updatedWord.Korean = updatedWord.Korean?.Trim() ?? string.Empty;
            updatedWord.Translation = updatedWord.Translation?.Trim() ?? string.Empty;
            updatedWord.Example = string.IsNullOrWhiteSpace(updatedWord.Example) ? null : updatedWord.Example.Trim();

            ModelValidationHelper.ValidateAndThrow(updatedWord);

            var word = await _context.Words.FirstOrDefaultAsync(w => w.Id == updatedWord.Id);
            if (word == null)
                throw new ValidationException("Слово не найдено.");

            word.Korean = updatedWord.Korean;
            word.Translation = updatedWord.Translation;
            word.Example = updatedWord.Example;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await EnsureTeacherAsync();

            var word = await _context.Words.FirstOrDefaultAsync(w => w.Id == id);
            if (word == null)
                throw new ValidationException("Слово не найдено.");

            _context.Words.Remove(word);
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