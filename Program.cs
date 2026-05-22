using CaloriesApp.Services;
using Microsoft.EntityFrameworkCore;
using CaloriesApp.Data;
using CaloriesApp.Components;
using CaloriesApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Ajouter les composants Blazor Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Base de données SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services métier
builder.Services.AddScoped<IngredientService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<CuisineTypeService>();
builder.Services.AddScoped<RecipeService>();
builder.Services.AddScoped<RecipeIngredientService>();

// Services d'authentification (Sign In / Sign Up)
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SessionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Initialisation de la base de données avec des données de départ
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Crée les tables si elles n'existent pas (EnsureCreated remplace les migrations pour débutants)
    context.Database.EnsureCreated();

    if (!context.Units.Any())
    {
        context.Units.AddRange(
            new Unit { Name = "Gramme",          Symbol = "g"     },
            new Unit { Name = "Litre",           Symbol = "L"     },
            new Unit { Name = "Pièce",           Symbol = "pc"    },
            new Unit { Name = "Cuillère à soupe",Symbol = "cs"    },
            new Unit { Name = "Tasse",           Symbol = "tasse" }
        );
        context.SaveChanges();
    }

    if (!context.Ingredients.Any())
    {
        var g  = context.Units.First(u => u.Symbol == "g");
        var L  = context.Units.First(u => u.Symbol == "L");
        var pc = context.Units.First(u => u.Symbol == "pc");

        context.Ingredients.AddRange(
            new Ingredient { Name = "Sucre",          CaloriesPerUnit = 4,    UnitId = g.Id  },
            new Ingredient { Name = "Lait",           CaloriesPerUnit = 42,   UnitId = L.Id  },
            new Ingredient { Name = "Œuf",            CaloriesPerUnit = 70,   UnitId = pc.Id },
            new Ingredient { Name = "Farine",         CaloriesPerUnit = 3.6,  UnitId = g.Id  },
            new Ingredient { Name = "Huile d'olive",  CaloriesPerUnit = 8.8,  UnitId = g.Id  },
            new Ingredient { Name = "Tomate",         CaloriesPerUnit = 18,   UnitId = pc.Id },
            new Ingredient { Name = "Poulet (blanc)", CaloriesPerUnit = 1.65, UnitId = g.Id  }
        );
        context.SaveChanges();
    }

    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { Name = "Petit-déjeuner" },
            new Category { Name = "Déjeuner"       },
            new Category { Name = "Dîner"          },
            new Category { Name = "Dessert"        }
        );
        context.SaveChanges();
    }

    if (!context.CuisineTypes.Any())
    {
        context.CuisineTypes.AddRange(
            new CuisineType { Name = "Tunisienne"      },
            new CuisineType { Name = "Italienne"       },
            new CuisineType { Name = "Française"       },
            new CuisineType { Name = "Méditerranéenne" },
            new CuisineType { Name = "Internationale"  }
        );
        context.SaveChanges();
    }
}

app.Run();
