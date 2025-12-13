namespace KoreanLessonsPlatform.Models
{
    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;        // Название урока
        public string Description { get; set; } = string.Empty;  // Краткое описание
        public string Content { get; set; } = string.Empty;      // Полный текст урока
    }
}
