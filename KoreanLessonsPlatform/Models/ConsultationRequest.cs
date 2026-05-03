using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public enum ConsultationStatus
    {
        New,
        Accepted,
        Completed,
        Cancelled
    }

    public class ConsultationRequest
    {
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        public User? Student { get; set; }

        [Required(ErrorMessage = "Выберите тему консультации.")]
        [StringLength(100, ErrorMessage = "Тема консультации должна быть не длиннее 100 символов.")]
        public string Topic { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Комментарий должен быть не длиннее 500 символов.")]
        public string Comment { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ConsultantName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ConsultantSpecialization { get; set; } = string.Empty;

        public ConsultationStatus Status { get; set; } = ConsultationStatus.New;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}