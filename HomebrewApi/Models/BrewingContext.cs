using Microsoft.EntityFrameworkCore;

namespace HomebrewApi.Models
{
    public class BrewingContext : DbContext
    {
        public virtual DbSet<BeerStyle> BeerStyles { get; set; } = null!;
        public virtual DbSet<Recipe> Recipes { get; set; } = null!;
        public virtual DbSet<Ingredient> Ingredients { get; set; } = null!;
        public virtual DbSet<RecipeIngredient> RecipeIngredients { get; set; } = null!;

        public BrewingContext(DbContextOptions<BrewingContext> options)
            : base(options)
        {
            Database.EnsureCreated(); 
        }
    }
}