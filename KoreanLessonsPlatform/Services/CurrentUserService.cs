using KoreanLessonsPlatform.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace KoreanLessonsPlatform.Services
{
    public class CurrentUserService
    {
        private readonly IJSRuntime _js;

        public CurrentUserService(IJSRuntime js)
        {
            _js = js;
        }

        public User? CurrentUser { get; private set; }

        public bool IsAuthenticated => CurrentUser != null;

        public async Task SetUserAsync(User user)
        {
            CurrentUser = user;

            var json = JsonSerializer.Serialize(user);
            await _js.InvokeVoidAsync("localStorage.setItem", "currentUser", json);
        }

        public async Task LoadUserAsync()
        {
            var json = await _js.InvokeAsync<string>("localStorage.getItem", "currentUser");

            if (!string.IsNullOrEmpty(json))
            {
                CurrentUser = JsonSerializer.Deserialize<User>(json);
            }
        }

        public async Task LogoutAsync()
        {
            CurrentUser = null;
            await _js.InvokeVoidAsync("localStorage.removeItem", "currentUser");
        }
    }
}