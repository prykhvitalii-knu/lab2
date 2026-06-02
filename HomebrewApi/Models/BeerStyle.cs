using System.ComponentModel.DataAnnotations;

namespace HomebrewApi.Models
{
    public class BeerStyle
    {
        public BeerStyle()
        {
            Recipes = new List<Recipe>();
        }

        public int Id { get; set; }

        [Required(ErrorMessage = "Поле не повинно бути порожнім")]
        [Display(Name = "Стиль пива")]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }

        public virtual ICollection<Recipe> Recipes { get; set; }
    }
}