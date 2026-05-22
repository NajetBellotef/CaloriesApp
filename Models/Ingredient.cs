namespace CaloriesApp.Models
{
    public class Ingredient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double CaloriesPerUnit { get; set; }

        public int UnitId { get; set; }
        public Unit? Unit { get; set; }
    }
}
