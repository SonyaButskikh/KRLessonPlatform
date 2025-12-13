using KoreanLessonsPlatform.Models;

namespace KoreanLessonsPlatform.Data
{
    public class AppData
    {
        public List<User> Users { get; set; } = new()
        {
            new User { Id = 1, Login = "teacher", Password = "1234", Role = "Teacher" },
            new User { Id = 2, Login = "student", Password = "1234", Role = "Student" }
        };

        public List<Lesson> Lessons { get; set; } = new()
        {
            new Lesson
            {
                Id = 1,
                Title = "Алфавит Хангыль",
                Description = "Введение в корейский алфавит",
                Content = "Здесь будет содержимое урока про хангыль..."
            }
        };

        public List<Material> Materials { get; set; } = new()
        {
            new Material { Id = 1, Word = "안녕하세요", Translation = "Здравствуйте" },
            new Material { Id = 2, Word = "사랑",      Translation = "Любовь" }
        };
    }
}
