using KoreanLessonsPlatform.Models;

namespace KoreanLessonsPlatform.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // ===== УРОКИ =====
            if (!context.Lessons.Any())
            {
                context.Lessons.AddRange(
                    new Lesson
                    {
                        Title = "Урок 1. Корейский алфавит: базовые гласные",
                        Description = "Изучение основных гласных хангыль и их чтения.",
                        Content = @"Хангыль — это корейская письменность. Начнём с базовых гласных.

ㅏ — а
ㅓ — о
ㅗ — о
ㅜ — у
ㅡ — ы
ㅣ — и

Эти гласные используются для построения слогов и слов. На первом этапе важно научиться узнавать их визуально и произносить вслух."
                    },
                    new Lesson
                    {
                        Title = "Урок 2. Базовые приветствия",
                        Description = "Простые слова и фразы для приветствия и вежливого общения.",
                        Content = @"В корейском языке очень важна вежливость.

안녕하세요 — здравствуйте
안녕 — привет
감사합니다 — спасибо
죄송합니다 — извините
네 — да
아니요 — нет

Эти выражения используются ежедневно и являются основой базового общения."
                    },
                    new Lesson
                    {
                        Title = "Урок 3. Знакомство и представление",
                        Description = "Как представиться и сказать, кто вы.",
                        Content = @"Чтобы представиться, полезно знать несколько базовых фраз:

저는 학생입니다. — Я студент.
저는 선생님입니다. — Я учитель.
이름이 뭐예요? — Как вас зовут?
저는 민수예요. — Я Минсу.
만나서 반갑습니다. — Приятно познакомиться.

В этом уроке важно запомнить структуру простого представления."
                    },
                    new Lesson
                    {
                        Title = "Урок 4. Числа от 1 до 10",
                        Description = "Изучение базовых корейских числительных.",
                        Content = @"Корейские числа часто используются в повседневной речи.

하나 — один
둘 — два
셋 — три
넷 — четыре
다섯 — пять
여섯 — шесть
일곱 — семь
여덟 — восемь
아홉 — девять
열 — десять

Эти числа пригодятся для покупок, времени и счёта предметов."
                    },
                    new Lesson
                    {
                        Title = "Урок 5. Дни недели и время",
                        Description = "Слова для обозначения дней недели и времени суток.",
                        Content = @"Дни недели и время — важная часть общения.

월요일 — понедельник
화요일 — вторник
수요일 — среда
목요일 — четверг
금요일 — пятница
토요일 — суббота
일요일 — воскресенье

오늘 — сегодня
내일 — завтра
어제 — вчера
아침 — утро
저녁 — вечер
밤 — ночь

Эти слова помогут говорить о расписании и планах."
                    },
                    new Lesson
                    {
                        Title = "Урок 6. Семья и люди",
                        Description = "Слова по теме семья и люди.",
                        Content = @"Семья — одна из базовых тем в изучении языка.

가족 — семья
어머니 — мама
아버지 — папа
형 — старший брат
누나 — старшая сестра
사람 — человек
친구 — друг

Примеры:
우리 가족은 다섯 명입니다. — В нашей семье пять человек.
친구를 만납니다. — Я встречаю друга."
                    },
                    new Lesson
                    {
                        Title = "Урок 7. Еда и напитки",
                        Description = "Базовая лексика по теме еды.",
                        Content = @"Еда — одна из самых полезных тем для начинающего.

밥 — рис / еда
물 — вода
김치 — кимчи
고기 — мясо
과일 — фрукты
사과 — яблоко
우유 — молоко
빵 — хлеб
커피 — кофе
차 — чай

Примеры:
물을 마십니다. — Я пью воду.
밥을 먹어요. — Я ем рис / еду."
                    },
                    new Lesson
                    {
                        Title = "Урок 8. Учёба и школа",
                        Description = "Слова для общения в учебной среде.",
                        Content = @"Эта тема важна для описания обучения.

학교 — школа
학생 — студент / ученик
선생님 — учитель
공부 — учёба
책 — книга
공책 — тетрадь
연필 — карандаш
교실 — класс
시험 — тест / экзамен
질문 — вопрос

Примеры:
학교에 갑니다. — Я иду в школу.
공부를 합니다. — Я занимаюсь учёбой."
                    },
                    new Lesson
                    {
                        Title = "Урок 9. Дом и повседневные предметы",
                        Description = "Лексика для описания дома и окружающих предметов.",
                        Content = @"Эти слова нужны для простых бытовых описаний.

집 — дом
방 — комната
문 — дверь
창문 — окно
의자 — стул
책상 — стол

Примеры:
문을 엽니다. — Я открываю дверь.
창문을 닫습니다. — Я закрываю окно.
방이 작습니다. — Комната маленькая."
                    },
                    new Lesson
                    {
                        Title = "Урок 10. Простые действия и повседневные фразы",
                        Description = "Базовые глаголы и действия для ежедневного общения.",
                        Content = @"Глаголы помогают строить простые предложения.

가다 — идти
오다 — приходить
먹다 — есть
마시다 — пить
보다 — смотреть
하다 — делать
읽다 — читать
쓰다 — писать
듣다 — слушать
말하다 — говорить

Примеры:
학교에 갑니다. — Я иду в школу.
책을 읽습니다. — Я читаю книгу.
한국어를 말합니다. — Я говорю по-корейски."
                    }
                );

                context.SaveChanges();
            }

            // ===== СЛОВАРЬ =====
            if (!context.Words.Any())
            {
                context.Words.AddRange(
                    new Word { Korean = "안녕하세요", Translation = "Здравствуйте", Example = "안녕하세요! 만나서 반갑습니다." },
                    new Word { Korean = "안녕", Translation = "Привет", Example = "안녕! 오늘 어때?" },
                    new Word { Korean = "감사합니다", Translation = "Спасибо", Example = "도와줘서 감사합니다." },
                    new Word { Korean = "죄송합니다", Translation = "Извините", Example = "늦어서 죄송합니다." },
                    new Word { Korean = "네", Translation = "Да", Example = "네, 알겠습니다." },
                    new Word { Korean = "아니요", Translation = "Нет", Example = "아니요, 괜찮습니다." },
                    new Word { Korean = "사랑", Translation = "Любовь", Example = "사랑은 중요합니다." },
                    new Word { Korean = "가족", Translation = "Семья", Example = "우리 가족은 다섯 명입니다." },
                    new Word { Korean = "어머니", Translation = "Мама", Example = "어머니는 요리를 잘합니다." },
                    new Word { Korean = "아버지", Translation = "Папа", Example = "아버지는 회사에 갑니다." },
                    new Word { Korean = "형", Translation = "Старший брат", Example = "형이 집에 있습니다." },
                    new Word { Korean = "누나", Translation = "Старшая сестра", Example = "누나는 학생입니다." },
                    new Word { Korean = "하나", Translation = "Один", Example = "사과 하나 주세요." },
                    new Word { Korean = "둘", Translation = "Два", Example = "둘이서 갑니다." },
                    new Word { Korean = "셋", Translation = "Три", Example = "셋을 선택하세요." },
                    new Word { Korean = "넷", Translation = "Четыре", Example = "넷이 모였습니다." },
                    new Word { Korean = "다섯", Translation = "Пять", Example = "다섯 개 있습니다." },
                    new Word { Korean = "여섯", Translation = "Шесть", Example = "여섯 시에 만나요." },
                    new Word { Korean = "일곱", Translation = "Семь", Example = "일곱 명이 왔습니다." },
                    new Word { Korean = "여덟", Translation = "Восемь", Example = "여덟 개를 샀어요." },
                    new Word { Korean = "아홉", Translation = "Девять", Example = "아홉 살입니다." },
                    new Word { Korean = "열", Translation = "Десять", Example = "열 개 주세요." },

                    new Word { Korean = "월요일", Translation = "Понедельник", Example = "월요일에 학교에 갑니다." },
                    new Word { Korean = "화요일", Translation = "Вторник", Example = "화요일에 공부합니다." },
                    new Word { Korean = "수요일", Translation = "Среда", Example = "수요일에 만나요." },
                    new Word { Korean = "목요일", Translation = "Четверг", Example = "목요일에 시험이 있습니다." },
                    new Word { Korean = "금요일", Translation = "Пятница", Example = "금요일에 친구를 만납니다." },
                    new Word { Korean = "토요일", Translation = "Суббота", Example = "토요일에 쉽니다." },
                    new Word { Korean = "일요일", Translation = "Воскресенье", Example = "일요일에 교회에 갑니다." },

                    new Word { Korean = "밥", Translation = "Рис / еда", Example = "밥을 먹어요." },
                    new Word { Korean = "물", Translation = "Вода", Example = "물을 마십니다." },
                    new Word { Korean = "김치", Translation = "Кимчи", Example = "김치를 좋아합니다." },
                    new Word { Korean = "고기", Translation = "Мясо", Example = "고기를 먹습니다." },
                    new Word { Korean = "과일", Translation = "Фрукты", Example = "과일을 먹어요." },
                    new Word { Korean = "사과", Translation = "Яблоко", Example = "사과를 먹습니다." },
                    new Word { Korean = "우유", Translation = "Молоко", Example = "우유를 마십니다." },
                    new Word { Korean = "빵", Translation = "Хлеб", Example = "빵을 샀어요." },
                    new Word { Korean = "커피", Translation = "Кофе", Example = "커피를 마셔요." },
                    new Word { Korean = "차", Translation = "Чай / машина", Example = "차를 마십니다." },

                    new Word { Korean = "가다", Translation = "Идти", Example = "학교에 갑니다." },
                    new Word { Korean = "오다", Translation = "Приходить", Example = "집에 옵니다." },
                    new Word { Korean = "먹다", Translation = "Есть", Example = "밥을 먹어요." },
                    new Word { Korean = "마시다", Translation = "Пить", Example = "물을 마십니다." },
                    new Word { Korean = "보다", Translation = "Смотреть", Example = "영화를 봅니다." },
                    new Word { Korean = "하다", Translation = "Делать", Example = "공부를 합니다." },
                    new Word { Korean = "읽다", Translation = "Читать", Example = "책을 읽습니다." },
                    new Word { Korean = "쓰다", Translation = "Писать", Example = "글을 씁니다." },
                    new Word { Korean = "듣다", Translation = "Слушать", Example = "음악을 듣습니다." },
                    new Word { Korean = "말하다", Translation = "Говорить", Example = "한국어를 말합니다." },

                    new Word { Korean = "학교", Translation = "Школа", Example = "학교에 갑니다." },
                    new Word { Korean = "학생", Translation = "Студент", Example = "저는 학생입니다." },
                    new Word { Korean = "선생님", Translation = "Учитель", Example = "선생님을 만납니다." },
                    new Word { Korean = "공부", Translation = "Учёба", Example = "공부를 합니다." },
                    new Word { Korean = "책", Translation = "Книга", Example = "책을 읽습니다." },
                    new Word { Korean = "공책", Translation = "Тетрадь", Example = "공책에 씁니다." },
                    new Word { Korean = "연필", Translation = "Карандаш", Example = "연필로 씁니다." },
                    new Word { Korean = "교실", Translation = "Класс", Example = "교실에 학생이 많습니다." },
                    new Word { Korean = "시험", Translation = "Экзамен / тест", Example = "시험을 봅니다." },
                    new Word { Korean = "질문", Translation = "Вопрос", Example = "질문이 있습니다." },

                    new Word { Korean = "집", Translation = "Дом", Example = "집에 있습니다." },
                    new Word { Korean = "친구", Translation = "Друг", Example = "친구를 만납니다." },
                    new Word { Korean = "시간", Translation = "Время", Example = "시간이 없습니다." },
                    new Word { Korean = "오늘", Translation = "Сегодня", Example = "오늘 공부합니다." },
                    new Word { Korean = "내일", Translation = "Завтра", Example = "내일 만나요." },
                    new Word { Korean = "어제", Translation = "Вчера", Example = "어제 학교에 갔어요." },
                    new Word { Korean = "아침", Translation = "Утро", Example = "아침에 일어납니다." },
                    new Word { Korean = "저녁", Translation = "Вечер", Example = "저녁에 운동합니다." },
                    new Word { Korean = "밤", Translation = "Ночь", Example = "밤에 잠을 잡니다." },
                    new Word { Korean = "사람", Translation = "Человек", Example = "사람이 많습니다." },

                    new Word { Korean = "크다", Translation = "Большой", Example = "집이 큽니다." },
                    new Word { Korean = "작다", Translation = "Маленький", Example = "방이 작습니다." },
                    new Word { Korean = "좋다", Translation = "Хороший", Example = "날씨가 좋습니다." },
                    new Word { Korean = "나쁘다", Translation = "Плохой", Example = "기분이 나쁩니다." },
                    new Word { Korean = "빠르다", Translation = "Быстрый", Example = "차가 빠릅니다." },
                    new Word { Korean = "느리다", Translation = "Медленный", Example = "속도가 느립니다." },
                    new Word { Korean = "많다", Translation = "Много", Example = "사람이 많습니다." },
                    new Word { Korean = "적다", Translation = "Мало", Example = "시간이 적습니다." },
                    new Word { Korean = "예쁘다", Translation = "Красивый", Example = "꽃이 예쁩니다." },
                    new Word { Korean = "새롭다", Translation = "Новый", Example = "새로운 책을 샀어요." },

                    new Word { Korean = "열다", Translation = "Открывать", Example = "문을 엽니다." },
                    new Word { Korean = "닫다", Translation = "Закрывать", Example = "문을 닫습니다." },
                    new Word { Korean = "앉다", Translation = "Сидеть", Example = "의자에 앉습니다." },
                    new Word { Korean = "서다", Translation = "Стоять", Example = "여기에 섭니다." },
                    new Word { Korean = "자다", Translation = "Спать", Example = "밤에 잡니다." },
                    new Word { Korean = "일어나다", Translation = "Просыпаться", Example = "아침에 일어납니다." },
                    new Word { Korean = "만나다", Translation = "Встречать", Example = "친구를 만납니다." },
                    new Word { Korean = "배우다", Translation = "Учить", Example = "한국어를 배웁니다." },
                    new Word { Korean = "좋아하다", Translation = "Любить / нравиться", Example = "한국 음식을 좋아합니다." },
                    new Word { Korean = "필요하다", Translation = "Нуждаться", Example = "시간이 필요합니다." },

                    new Word { Korean = "문", Translation = "Дверь", Example = "문을 열어요." },
                    new Word { Korean = "창문", Translation = "Окно", Example = "창문을 닫습니다." },
                    new Word { Korean = "방", Translation = "Комната", Example = "방이 깨끗합니다." },
                    new Word { Korean = "의자", Translation = "Стул", Example = "의자에 앉으세요." },
                    new Word { Korean = "책상", Translation = "Стол", Example = "책상 위에 책이 있습니다." },
                    new Word { Korean = "길", Translation = "Дорога", Example = "길이 깁니다." },
                    new Word { Korean = "도시", Translation = "Город", Example = "서울은 큰 도시입니다." },
                    new Word { Korean = "나라", Translation = "Страна", Example = "한국은 아름다운 나라입니다." },
                    new Word { Korean = "한국", Translation = "Корея", Example = "한국어를 공부합니다." },
                    new Word { Korean = "한국어", Translation = "Корейский язык", Example = "한국어를 배웁니다." }
                );

                context.SaveChanges();
            }

            // ===== ПОЛЬЗОВАТЕЛИ =====
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User
                    {
                        FullName = "Ученик",
                        Login = "student",
                        Password = "1234",
                        Role = UserRole.Student
                    },
                    new User
                    {
                        FullName = "Преподаватель",
                        Login = "teacher",
                        Password = "1234",
                        Role = UserRole.Teacher
                    }
                );

                context.SaveChanges();
            }

            // ===== ТЕСТЫ =====
            if (!context.Tests.Any())
            {
                var lessons = context.Lessons.OrderBy(l => l.Id).ToList();

                foreach (var lesson in lessons)
                {
                    Test test;

                    switch (lesson.Title)
                    {
                        case "Урок 1. Корейский алфавит: базовые гласные":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по базовым гласным",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Как читается ㅣ?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "И", IsCorrect = true },
                                            new AnswerOption { Text = "А", IsCorrect = false },
                                            new AnswerOption { Text = "У", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Какая буква обозначает звук 'ы'?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "ㅡ", IsCorrect = true },
                                            new AnswerOption { Text = "ㅏ", IsCorrect = false },
                                            new AnswerOption { Text = "ㅗ", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 2. Базовые приветствия":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по приветствиям",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 안녕하세요?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Здравствуйте", IsCorrect = true },
                                            new AnswerOption { Text = "Пока", IsCorrect = false },
                                            new AnswerOption { Text = "Спасибо", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 감사합니다?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Спасибо", IsCorrect = true },
                                            new AnswerOption { Text = "Да", IsCorrect = false },
                                            new AnswerOption { Text = "Нет", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 3. Знакомство и представление":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по знакомству",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 저는 학생입니다.?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Я студент", IsCorrect = true },
                                            new AnswerOption { Text = "Я учитель", IsCorrect = false },
                                            new AnswerOption { Text = "Я дома", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Как сказать 'Приятно познакомиться'?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "만나서 반갑습니다", IsCorrect = true },
                                            new AnswerOption { Text = "감사합니다", IsCorrect = false },
                                            new AnswerOption { Text = "안녕히 가세요", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 4. Числа от 1 до 10":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по числам",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 셋?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Три", IsCorrect = true },
                                            new AnswerOption { Text = "Пять", IsCorrect = false },
                                            new AnswerOption { Text = "Семь", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Как по-корейски 'десять'?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "열", IsCorrect = true },
                                            new AnswerOption { Text = "아홉", IsCorrect = false },
                                            new AnswerOption { Text = "둘", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 5. Дни недели и время":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по дням недели и времени",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 월요일?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Понедельник", IsCorrect = true },
                                            new AnswerOption { Text = "Среда", IsCorrect = false },
                                            new AnswerOption { Text = "Воскресенье", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 내일?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Завтра", IsCorrect = true },
                                            new AnswerOption { Text = "Сегодня", IsCorrect = false },
                                            new AnswerOption { Text = "Вчера", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 6. Семья и люди":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по теме семья",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 가족?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Семья", IsCorrect = true },
                                            new AnswerOption { Text = "Друг", IsCorrect = false },
                                            new AnswerOption { Text = "Учитель", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 친구?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Друг", IsCorrect = true },
                                            new AnswerOption { Text = "Отец", IsCorrect = false },
                                            new AnswerOption { Text = "Человек", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 7. Еда и напитки":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по теме еда",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 물?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Вода", IsCorrect = true },
                                            new AnswerOption { Text = "Хлеб", IsCorrect = false },
                                            new AnswerOption { Text = "Кофе", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 사과?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Яблоко", IsCorrect = true },
                                            new AnswerOption { Text = "Фрукты", IsCorrect = false },
                                            new AnswerOption { Text = "Мясо", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 8. Учёба и школа":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по теме школа",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 학교?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Школа", IsCorrect = true },
                                            new AnswerOption { Text = "Класс", IsCorrect = false },
                                            new AnswerOption { Text = "Книга", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 선생님?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Учитель", IsCorrect = true },
                                            new AnswerOption { Text = "Студент", IsCorrect = false },
                                            new AnswerOption { Text = "Вопрос", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 9. Дом и повседневные предметы":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по теме дом",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 문?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Дверь", IsCorrect = true },
                                            new AnswerOption { Text = "Окно", IsCorrect = false },
                                            new AnswerOption { Text = "Комната", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 책상?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Стол", IsCorrect = true },
                                            new AnswerOption { Text = "Стул", IsCorrect = false },
                                            new AnswerOption { Text = "Дом", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        case "Урок 10. Простые действия и повседневные фразы":
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = "Тест по базовым действиям",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Что означает 가다?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Идти", IsCorrect = true },
                                            new AnswerOption { Text = "Пить", IsCorrect = false },
                                            new AnswerOption { Text = "Читать", IsCorrect = false }
                                        }
                                    },
                                    new Question
                                    {
                                        Text = "Что означает 읽다?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Читать", IsCorrect = true },
                                            new AnswerOption { Text = "Слушать", IsCorrect = false },
                                            new AnswerOption { Text = "Говорить", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;

                        default:
                            test = new Test
                            {
                                LessonId = lesson.Id,
                                Title = $"Тест по теме: {lesson.Title}",
                                Questions = new List<Question>
                                {
                                    new Question
                                    {
                                        Text = "Вы изучили материал этого урока?",
                                        Options = new List<AnswerOption>
                                        {
                                            new AnswerOption { Text = "Да", IsCorrect = true },
                                            new AnswerOption { Text = "Нет", IsCorrect = false },
                                            new AnswerOption { Text = "Пока не уверен", IsCorrect = false }
                                        }
                                    }
                                }
                            };
                            break;
                    }

                    context.Tests.Add(test);
                }

                context.SaveChanges();
            }
        }
    }
}