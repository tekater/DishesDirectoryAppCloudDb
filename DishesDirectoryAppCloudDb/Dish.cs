using Microsoft.EntityFrameworkCore;

namespace DishesDirectoryAppCloudDb
{
    public class Dish
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Weight { get; set; }
        [Precision(19,4)]
        public decimal Price { get; set; }

        public Dish() { }
    }
}
