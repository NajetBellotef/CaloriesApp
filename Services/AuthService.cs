using CaloriesApp.Data;
using CaloriesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CaloriesApp.Services
{
    // Service pour gérer la connexion et l'inscription
    public class AuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        // Connexion : vérifie email + mot de passe
        public async Task<User?> LoginAsync(string email, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
        }

        // Inscription : crée un nouveau compte
        public async Task<bool> RegisterAsync(string fullName, string email, string password)
        {
            // Vérifie si l'email est déjà utilisé
            bool exists = await _context.Users.AnyAsync(u => u.Email == email);
            if (exists) return false;

            var user = new User
            {
                FullName = fullName,
                Email = email,
                Password = password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
