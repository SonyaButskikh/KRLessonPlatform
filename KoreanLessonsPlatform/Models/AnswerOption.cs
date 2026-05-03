using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public class AnswerOption
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Некорректный вопрос.")]
        public int QuestionId { get; set; }

        [Required(ErrorMessage = "Текст варианта ответа обязателен.")]
        [StringLength(300, MinimumLength = 1, ErrorMessage = "Вариант ответа должен содержать от 1 до 300 символов.")]
        public string Text { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }
}