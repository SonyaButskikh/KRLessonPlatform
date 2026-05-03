using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public class Lesson
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название урока обязательно.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Название урока должно содержать от 3 до 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Описание урока не должно превышать 500 символов.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Содержимое урока обязательно.")]
        [StringLength(5000, MinimumLength = 3, ErrorMessage = "Содержимое урока должно содержать от 3 до 5000 символов.")]
        public string Content { get; set; } = string.Empty;
    }
}