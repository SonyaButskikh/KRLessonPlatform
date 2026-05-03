using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public class Test
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Некорректный урок.")]
        public int LessonId { get; set; }

        [Required(ErrorMessage = "Название теста обязательно.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Название теста должно содержать от 3 до 200 символов.")]
        public string Title { get; set; } = string.Empty;

        public List<Question> Questions { get; set; } = new();
    }
}