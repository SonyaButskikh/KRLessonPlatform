using KoreanLessonsPlatform.Components;
using KoreanLessonsPlatform.Data;

var builder = WebApplication.CreateBuilder(args);

// Добавляем поддержку компонентов Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Регистрируем наш "источник данных" (имитация базы данных)
builder.Services.AddSingleton<AppData>();

var app = builder.Build();

// Настройки для продакшена
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Маршрутизация компонентов
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
