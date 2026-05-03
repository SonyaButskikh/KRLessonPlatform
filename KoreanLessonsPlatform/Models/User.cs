using System.ComponentModel.DataAnnotations;

namespace KoreanLessonsPlatform.Models
{
    public enum UserRole
    {
        Student,
        Teacher
    }

    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ФИО обязательно.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "ФИО должно содержать от 2 до 150 символов.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Логин обязателен.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 50 символов.")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен.")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен содержать от 4 до 100 символов.")]
        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; }
    }
}