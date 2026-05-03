using System.ComponentModel.DataAnnotations;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateAsync(string login, string password)
        {
            var normalizedLogin = (login ?? string.Empty).Trim().ToLowerInvariant();
            var normalizedPassword = (password ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(normalizedLogin) || string.IsNullOrWhiteSpace(normalizedPassword))
                return null;

            return await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Login.ToLower() == normalizedLogin &&
                    u.Password == normalizedPassword);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        public async Task<bool> LoginExistsAsync(string login)
        {
            var normalizedLogin = (login ?? string.Empty).Trim().ToLowerInvariant();

            return await _context.Users.AnyAsync(u => u.Login.ToLower() == normalizedLogin);
        }

        public async Task<bool> RegisterAsync(string fullName, string login, string password)
        {
            var user = new User
            {
                FullName = (fullName ?? string.Empty).Trim(),
                Login = (login ?? string.Empty).Trim().ToLowerInvariant(),
                Password = (password ?? string.Empty).Trim(),
                Role = UserRole.Student
            };

            ModelValidationHelper.ValidateAndThrow(user);

            if (await _context.Users.AnyAsync(u => u.Login.ToLower() == user.Login))
                return false;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task AddAsync(User user)
        {
            if (user == null)
                throw new ValidationException("Пользователь не был передан.");

            user.FullName = user.FullName?.Trim() ?? string.Empty;
            user.Login = user.Login?.Trim().ToLowerInvariant() ?? string.Empty;
            user.Password = user.Password?.Trim() ?? string.Empty;

            ModelValidationHelper.ValidateAndThrow(user);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}