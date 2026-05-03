namespace KoreanLessonsPlatform.Models
{
    public class TestResult
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int TestId { get; set; }

        public int CorrectAnswers { get; set; }

        public int TotalQuestions { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.Now;

        public Test? Test { get; set; }
    }
}