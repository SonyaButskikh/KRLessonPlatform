namespace KoreanLessonsPlatform.Models
{
    public class CompletedLesson
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int LessonId { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.Now;

        public Lesson? Lesson { get; set; }
    }
}