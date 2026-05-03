using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public class Word
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Корейское слово обязательно.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Корейское слово должно содержать от 1 до 100 символов.")]
        public string Korean { get; set; } = string.Empty;

        [Required(ErrorMessage = "Перевод обязателен.")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Перевод должен содержать от 1 до 200 символов.")]
        public string Translation { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Пример использования не должен превышать 500 символов.")]
        public string? Example { get; set; }
    }
}