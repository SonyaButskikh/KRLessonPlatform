using System.ComponentModel.DataAnnotations;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class TestService
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentUserService _currentUserService;

        public TestService(ApplicationDbContext context, CurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Test?> GetByLessonIdAsync(int lessonId)
        {
            return await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.LessonId == lessonId);
        }

        public async Task SaveResultAsync(int userId, int testId, int correctAnswers, int totalQuestions)
        {
            var dbUser = await GetCurrentUserFromDatabaseAsync();

            if (dbUser.Role != UserRole.Student)
                throw new UnauthorizedAccessException("Результаты тестов может сохранять только студент.");

            if (dbUser.Id != userId)
                userId = dbUser.Id;

            if (totalQuestions <= 0)
                throw new ValidationException("Количество вопросов должно быть больше нуля.");

            if (correctAnswers < 0 || correctAnswers > totalQuestions)
                throw new ValidationException("Некорректный результат теста.");

            var testExists = await _context.Tests.AnyAsync(t => t.Id == testId);
            if (!testExists)
                throw new ValidationException("Тест не найден.");

            var result = new TestResult
            {
                UserId = userId,
                TestId = testId,
                CorrectAnswers = correctAnswers,
                TotalQuestions = totalQuestions,
                CompletedAt = DateTime.Now
            };

            _context.TestResults.Add(result);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TestResult>> GetResultsByUserIdAsync(int userId)
        {
            return await _context.TestResults
                .Include(r => r.Test)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CompletedAt)
                .ToListAsync();
        }

        public async Task AddSimpleTestAsync(
            int lessonId,
            string testTitle,
            string questionText,
            string option1,
            string option2,
            string option3,
            int correctOptionNumber)
        {
            await EnsureTeacherAsync();

            await ValidateSimpleTestAsync(
                lessonId,
                testTitle,
                questionText,
                option1,
                option2,
                option3,
                correctOptionNumber);

            var test = new Test
            {
                LessonId = lessonId,
                Title = testTitle.Trim(),
                Questions = new List<Question>
                {
                    new Question
                    {
                        Text = questionText.Trim(),
                        Options = new List<AnswerOption>
                        {
                            new AnswerOption
                            {
                                Text = option1.Trim(),
                                IsCorrect = correctOptionNumber == 1
                            },
                            new AnswerOption
                            {
                                Text = option2.Trim(),
                                IsCorrect = correctOptionNumber == 2
                            },
                            new AnswerOption
                            {
                                Text = option3.Trim(),
                                IsCorrect = correctOptionNumber == 3
                            }
                        }
                    }
                }
            };

            ModelValidationHelper.ValidateAndThrow(test);
            ModelValidationHelper.ValidateAndThrow(test.Questions[0]);
            foreach (var option in test.Questions[0].Options)
            {
                ModelValidationHelper.ValidateAndThrow(option);
            }

            _context.Tests.Add(test);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateSimpleTestAsync(
            int testId,
            int lessonId,
            string testTitle,
            string questionText,
            string option1,
            string option2,
            string option3,
            int correctOptionNumber)
        {
            await EnsureTeacherAsync();

            await ValidateSimpleTestAsync(
                lessonId,
                testTitle,
                questionText,
                option1,
                option2,
                option3,
                correctOptionNumber);

            var test = await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == testId);

            if (test == null)
                throw new ValidationException("Тест не найден.");

            test.LessonId = lessonId;
            test.Title = testTitle.Trim();

            var question = test.Questions.FirstOrDefault();
            if (question == null)
            {
                question = new Question();
                test.Questions.Add(question);
            }

            question.Text = questionText.Trim();

            while (question.Options.Count < 3)
            {
                question.Options.Add(new AnswerOption());
            }

            var orderedOptions = question.Options.OrderBy(o => o.Id).ToList();

            orderedOptions[0].Text = option1.Trim();
            orderedOptions[0].IsCorrect = correctOptionNumber == 1;

            orderedOptions[1].Text = option2.Trim();
            orderedOptions[1].IsCorrect = correctOptionNumber == 2;

            orderedOptions[2].Text = option3.Trim();
            orderedOptions[2].IsCorrect = correctOptionNumber == 3;

            if (orderedOptions.Count > 3)
            {
                var extraOptions = orderedOptions.Skip(3).ToList();
                _context.AnswerOptions.RemoveRange(extraOptions);
            }

            if (test.Questions.Count > 1)
            {
                var extraQuestions = test.Questions.Skip(1).ToList();
                _context.Questions.RemoveRange(extraQuestions);
            }

            ModelValidationHelper.ValidateAndThrow(test);
            ModelValidationHelper.ValidateAndThrow(question);
            foreach (var option in orderedOptions.Take(3))
            {
                ModelValidationHelper.ValidateAndThrow(option);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<Test>> GetAllAsync()
        {
            return await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .OrderBy(t => t.Id)
                .ToListAsync();
        }

        public async Task<Test?> GetByIdAsync(int id)
        {
            return await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task DeleteTestAsync(int id)
        {
            await EnsureTeacherAsync();

            var test = await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test == null)
                throw new ValidationException("Тест не найден.");

            _context.Tests.Remove(test);
            await _context.SaveChangesAsync();
        }

        private async Task ValidateSimpleTestAsync(
            int lessonId,
            string testTitle,
            string questionText,
            string option1,
            string option2,
            string option3,
            int correctOptionNumber)
        {
            if (lessonId <= 0)
                throw new ValidationException("Выберите урок для теста.");

            var lessonExists = await _context.Lessons.AnyAsync(l => l.Id == lessonId);
            if (!lessonExists)
                throw new ValidationException("Выбранный урок не найден.");

            if (string.IsNullOrWhiteSpace(testTitle))
                throw new ValidationException("Введите название теста.");

            if (string.IsNullOrWhiteSpace(questionText))
                throw new ValidationException("Введите текст вопроса.");

            if (string.IsNullOrWhiteSpace(option1) ||
                string.IsNullOrWhiteSpace(option2) ||
                string.IsNullOrWhiteSpace(option3))
            {
                throw new ValidationException("Заполните все варианты ответа.");
            }

            if (correctOptionNumber < 1 || correctOptionNumber > 3)
                throw new ValidationException("Некорректный правильный вариант ответа.");

            var options = new[]
            {
                option1.Trim(),
                option2.Trim(),
                option3.Trim()
            };

            if (options.Any(o => o.Length > 300))
                throw new ValidationException("Каждый вариант ответа должен быть не длиннее 300 символов.");

            if (options.Distinct(StringComparer.OrdinalIgnoreCase).Count() < 3)
                throw new ValidationException("Варианты ответа должны отличаться друг от друга.");
        }

        private async Task EnsureTeacherAsync()
        {
            var dbUser = await GetCurrentUserFromDatabaseAsync();

            if (dbUser.Role != UserRole.Teacher)
                throw new UnauthorizedAccessException("Это действие доступно только преподавателю.");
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