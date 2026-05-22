namespace CaloriesApp.Models
{
    public class Recipe
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Servings { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int CuisineTypeId { get; set; }
        public CuisineType? CuisineType { get; set; }

        public List<RecipeIngredient> RecipeIngredients { get; set; } = new();
    }
}
