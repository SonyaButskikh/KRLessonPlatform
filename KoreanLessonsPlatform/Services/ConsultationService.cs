using System.ComponentModel.DataAnnotations;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class ConsultationService
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentUserService _currentUserService;

        public ConsultationService(ApplicationDbContext context, CurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<List<ConsultationRequest>> GetCurrentStudentRequestsAsync()
        {
            var user = await GetCurrentUserFromDatabaseAsync();

            if (user.Role != UserRole.Student)
                throw new UnauthorizedAccessException("Заявки на консультации доступны только ученику.");

            return await _context.ConsultationRequests
                .Where(r => r.StudentId == user.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<ConsultationRequest>> GetAllRequestsAsync()
        {
            var user = await GetCurrentUserFromDatabaseAsync();

            if (user.Role != UserRole.Teacher)
                throw new UnauthorizedAccessException("Просмотр всех заявок доступен только преподавателю.");

            return await _context.ConsultationRequests
                .Include(r => r.Student)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task CreateRequestAsync(string topic, string comment, string consultantName, string consultantSpecialization)
        {
            var user = await GetCurrentUserFromDatabaseAsync();

            if (user.Role != UserRole.Student)
                throw new UnauthorizedAccessException("Создавать заявку на консультацию может только ученик.");

            topic = topic?.Trim() ?? string.Empty;
            comment = comment?.Trim() ?? string.Empty;
            consultantName = consultantName?.Trim() ?? string.Empty;
            consultantSpecialization = consultantSpecialization?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(topic))
                throw new ValidationException("Выберите тему консультации.");

            if (string.IsNullOrWhiteSpace(consultantName))
                throw new ValidationException("Сначала найдите свободного преподавателя.");

            var request = new ConsultationRequest
            {
                StudentId = user.Id,
                Topic = topic,
                Comment = comment,
                ConsultantName = consultantName,
                ConsultantSpecialization = consultantSpecialization,
                Status = ConsultationStatus.New,
                CreatedAt = DateTime.Now
            };

            ModelValidationHelper.ValidateAndThrow(request);

            _context.ConsultationRequests.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(int requestId, ConsultationStatus status)
        {
            var user = await GetCurrentUserFromDatabaseAsync();

            if (user.Role != UserRole.Teacher)
                throw new UnauthorizedAccessException("Менять статус заявки может только преподаватель.");

            var request = await _context.ConsultationRequests.FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
                throw new ValidationException("Заявка на консультацию не найдена.");

            request.Status = status;
            await _context.SaveChangesAsync();
        }

        private async Task<User> GetCurrentUserFromDatabaseAsync()
        {
            var currentUser = _currentUserService.CurrentUser;

            if (currentUser == null)
                throw new UnauthorizedAccessException("Сначала выполните вход.");

            var dbUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == currentUser.Id);

            if (dbUser == null)
                throw new UnauthorizedAccessException("Пользователь не найден. Выполните вход заново.");

            return dbUser;
        }
    }
}