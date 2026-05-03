using KoreanLessonsPlatform.Models;

namespace KoreanLessonsPlatform.Data
{
    public class AppData
    {
        public List<User> Users { get; set; } = new()
        {
            new User
            {
                Id = 1,
                FullName = "Преподаватель",
                Login = "teacher",
                Password = "1234",
                Role = UserRole.Teacher
            },
            new User
            {
                Id = 2,
                FullName = "Ученик",
                Login = "student",
                Password = "1234",
                Role = UserRole.Student
            }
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
            new Material
            {
                Id = 1,
                Title = "Приветствие на корейском",
                Category = "Фразы",
                Level = "Начальный",
                SortOrder = 1,
                Content = "안녕하세요 — здравствуйте. Это базовое вежливое приветствие, которое можно использовать при общении с преподавателем, незнакомыми людьми и старшими."
            },
            new Material
            {
                Id = 2,
                Title = "Слово 사랑",
                Category = "Лексика",
                Level = "Начальный",
                SortOrder = 2,
                Content = "사랑 означает любовь. Это распространённое корейское слово, которое часто встречается в песнях, фильмах и повседневной речи."
            }
        };
    }
}