using System.ComponentModel.DataAnnotations;
namespace eShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Iveskite pavadinima")]
        public string Name { get; set; } = "";

        [Range(0.01, 10000, ErrorMessage = "Kaina turi buti didesne uz 0")]
        public decimal Price { get; set; }
        public string Description { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        [Required(ErrorMessage = "Iveskite kategorija")]
        public string Category { get; set; } = "";
    }
}
