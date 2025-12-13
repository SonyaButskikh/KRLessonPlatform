namespace KoreanLessonsPlatform.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string Word { get; set; } = string.Empty;        // Корейское слово
        public string Translation { get; set; } = string.Empty; // Перевод
    }
}
