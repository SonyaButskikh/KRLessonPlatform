using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public class Material
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название материала.")]
        [StringLength(200, ErrorMessage = "Название материала должно быть не длиннее 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите категорию материала.")]
        [StringLength(100, ErrorMessage = "Категория должна быть не длиннее 100 символов.")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите уровень материала.")]
        [StringLength(50, ErrorMessage = "Уровень должен быть не длиннее 50 символов.")]
        public string Level { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите содержимое материала.")]
        public string Content { get; set; } = string.Empty;

        public int SortOrder { get; set; }
    }
}