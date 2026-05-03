using System.ComponentModel.DataAnnotations;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace KoreanLessonsPlatform.Services
{
    public class MaterialService
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentUserService _currentUserService;

        public MaterialService(ApplicationDbContext context, CurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<List<Material>> GetAllAsync()
        {
            await EnsureDefaultMaterialsAsync();

            return await _context.Materials
                .OrderBy(m => m.SortOrder)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<List<string>> GetCategoriesAsync()
        {
            await EnsureDefaultMaterialsAsync();

            return await _context.Materials
                .Select(m => m.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<Material?> GetByIdAsync(int id)
        {
            await EnsureDefaultMaterialsAsync();

            return await _context.Materials
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddAsync(Material material)
        {
            await EnsureTeacherAsync();

            if (material == null)
                throw new ValidationException("Материал не был передан.");

            NormalizeMaterial(material);
            ModelValidationHelper.ValidateAndThrow(material);

            _context.Materials.Add(material);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Material updatedMaterial)
        {
            await EnsureTeacherAsync();

            if (updatedMaterial == null)
                throw new ValidationException("Материал не был передан.");

            NormalizeMaterial(updatedMaterial);
            ModelValidationHelper.ValidateAndThrow(updatedMaterial);

            var existingMaterial = await _context.Materials
                .FirstOrDefaultAsync(m => m.Id == updatedMaterial.Id);

            if (existingMaterial == null)
                throw new ValidationException("Материал не найден.");

            existingMaterial.Title = updatedMaterial.Title;
            existingMaterial.Category = updatedMaterial.Category;
            existingMaterial.Level = updatedMaterial.Level;
            existingMaterial.Content = updatedMaterial.Content;
            existingMaterial.SortOrder = updatedMaterial.SortOrder;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await EnsureTeacherAsync();

            var material = await _context.Materials.FirstOrDefaultAsync(m => m.Id == id);

            if (material == null)
                throw new ValidationException("Материал не найден.");

            _context.Materials.Remove(material);
            await _context.SaveChangesAsync();
        }

        private static void NormalizeMaterial(Material material)
        {
            material.Title = material.Title?.Trim() ?? string.Empty;
            material.Category = material.Category?.Trim() ?? string.Empty;
            material.Level = material.Level?.Trim() ?? string.Empty;
            material.Content = material.Content?.Trim() ?? string.Empty;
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

        private async Task EnsureDefaultMaterialsAsync()
        {
            if (await _context.Materials.AnyAsync())
                return;

            var defaultMaterials = new List<Material>
            {
                new Material
                {
                    Title = "Хангыль: как устроен корейский алфавит",
                    Category = "Алфавит",
                    Level = "Начальный",
                    SortOrder = 1,
                    Content = @"Хангыль — это корейская письменность. В отличие от иероглифов, хангыль является буквенной системой.

Корейский слог обычно строится из согласной и гласной. Например:

ㄱ + ㅏ = 가
ㄴ + ㅏ = 나
ㅁ + ㅏ = 마

Важно запомнить, что буквы в корейском языке объединяются в слоговые блоки. Поэтому слово выглядит не как длинная цепочка отдельных букв, а как набор компактных слогов."
                },
                new Material
                {
                    Title = "Базовые гласные",
                    Category = "Алфавит",
                    Level = "Начальный",
                    SortOrder = 2,
                    Content = @"Основные корейские гласные:

ㅏ — а
ㅓ — о
ㅗ — о
ㅜ — у
ㅡ — ы
ㅣ — и

На начальном этапе важно научиться узнавать эти знаки визуально и произносить их вслух. После этого можно переходить к сочетанию гласных с согласными."
                },
                new Material
                {
                    Title = "Вежливость в корейском языке",
                    Category = "Общение",
                    Level = "Начальный",
                    SortOrder = 3,
                    Content = @"В корейском языке большое значение имеет уровень вежливости.

Например:

안녕하세요 — здравствуйте
감사합니다 — спасибо
죄송합니다 — извините

Эти формы подходят для общения с преподавателем, незнакомыми людьми и старшими. Для учебного проекта важно показать, что язык изучается не только как набор слов, но и как часть культуры общения."
                },
                new Material
                {
                    Title = "Структура простого предложения",
                    Category = "Грамматика",
                    Level = "Начальный",
                    SortOrder = 4,
                    Content = @"В корейском языке порядок слов часто отличается от русского.

Типичная структура:

Подлежащее + дополнение + сказуемое

Пример:

저는 한국어를 공부합니다.
Я изучаю корейский язык.

저는 — я
한국어를 — корейский язык
공부합니다 — изучаю

Сказуемое обычно находится в конце предложения."
                },
                new Material
                {
                    Title = "Частицы 은/는",
                    Category = "Грамматика",
                    Level = "Начальный",
                    SortOrder = 5,
                    Content = @"Частицы 은 и 는 помогают выделить тему предложения.

은 используется после слова, которое заканчивается на согласную.
는 используется после слова, которое заканчивается на гласную.

Примеры:

저는 학생입니다. — Я студент.
이 사람은 선생님입니다. — Этот человек преподаватель.

На начальном уровне достаточно понимать, что эти частицы показывают, о ком или о чём говорится в предложении."
                },
                new Material
                {
                    Title = "Частицы 을/를",
                    Category = "Грамматика",
                    Level = "Начальный",
                    SortOrder = 6,
                    Content = @"Частицы 을 и 를 показывают объект действия.

을 используется после слова, которое заканчивается на согласную.
를 используется после слова, которое заканчивается на гласную.

Примеры:

책을 읽습니다. — Читаю книгу.
물을 마십니다. — Пью воду.
한국어를 공부합니다. — Изучаю корейский язык.

Эти частицы часто встречаются в простых учебных предложениях."
                },
                new Material
                {
                    Title = "Полезные фразы для знакомства",
                    Category = "Фразы",
                    Level = "Начальный",
                    SortOrder = 7,
                    Content = @"Базовые фразы для знакомства:

이름이 뭐예요? — Как вас зовут?
저는 민수예요. — Я Минсу.
만나서 반갑습니다. — Приятно познакомиться.
저는 학생입니다. — Я студент.
저는 한국어를 공부합니다. — Я изучаю корейский язык.

Эти фразы можно использовать как основу для первого диалога."
                },
                new Material
                {
                    Title = "Корейские числа от 1 до 10",
                    Category = "Числа",
                    Level = "Начальный",
                    SortOrder = 8,
                    Content = @"Базовые корейские числа:

하나 — один
둘 — два
셋 — три
넷 — четыре
다섯 — пять
여섯 — шесть
일곱 — семь
여덟 — восемь
아홉 — девять
열 — десять

Они используются при счёте предметов, людей и в простых бытовых ситуациях."
                }
            };

            _context.Materials.AddRange(defaultMaterials);
            await _context.SaveChangesAsync();
        }
    }
}