using CaloriesApp.Models;

namespace CaloriesApp.Services
{
    // Service de session pour garder l'utilisateur connecté
    // Utilise Scoped : une instance par connexion SignalR (circuit Blazor)
    // C'est la façon correcte pour Blazor Server
    public class SessionService
    {
        public User? CurrentUser { get; private set; }

        // Vrai si un utilisateur est connecté
        public bool IsLoggedIn => CurrentUser != null;

        // Événement pour notifier les composants du changement d'état
        public event Action? OnChange;

        public void SetUser(User user)
        {
            CurrentUser = user;
            NotifyStateChanged();
        }

        public void Logout()
        {
            CurrentUser = null;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
