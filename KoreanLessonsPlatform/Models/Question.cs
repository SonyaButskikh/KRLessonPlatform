using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public class Question
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Некорректный тест.")]
        public int TestId { get; set; }

        [Required(ErrorMessage = "Текст вопроса обязателен.")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Текст вопроса должен содержать от 3 до 500 символов.")]
        public string Text { get; set; } = string.Empty;

        public List<AnswerOption> Options { get; set; } = new();
    }
}