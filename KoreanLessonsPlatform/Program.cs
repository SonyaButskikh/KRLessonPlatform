using KoreanLessonsPlatform.Components;
using KoreanLessonsPlatform.Data;
using KoreanLessonsPlatform.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=korean_lessons.db"));

builder.Services.AddScoped<LessonService>();
builder.Services.AddScoped<WordService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<TestService>();
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddScoped<ProgressService>();
builder.Services.AddScoped<ConsultationService>();
builder.Services.AddScoped<MaterialService>();

builder.Services.AddSingleton<AppData>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    DbInitializer.Seed(db);
}

app.Run();