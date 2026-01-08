using Microsoft.EntityFrameworkCore;
using SportShop.Models;
using System.Linq;

namespace SportShop.Data
{
    public static class DbInitializer
    {
        public static void Initialize(SportShopDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Products.Any())
            {
                return;
            }

            var products = new List<Product>
            {
                new Product 
    {
        Name = "Беговые кроссовки Nike Air Zoom",
        Description = "Легкие беговые кроссовки с амортизацией для комфортного бега",
        Price = 8900,
        ImageUrl = "https://img.joomcdn.net/0503be2d6f4fcfcee310e575a0603267cee22e30_original.jpeg",
        StockQuantity = 15
    },
    
    new Product 
    {
        Name = "Гантели разборные 20 кг",
        Description = "Набор гантелей с блинами от 1 до 20 кг, стальной гриф",
        Price = 5500,
        ImageUrl = "https://images.tomas.by/i3/firms/49/5353/5353378/pic_110be59ef699112_1024x3000_1.webp.jpg",
        StockQuantity = 5
    },
    new Product 
    {
        Name = "Йога-мат",
        Description = "Экологичный коврик для йоги",
        Price = 699,
        ImageUrl = "https://cdn1.ozone.ru/s3/multimedia-1-q/6995849210.jpg",
        StockQuantity = 12
    },
    new Product 
    {
        Name = "Ракетка для большого тенниса",
        Description = "Профессиональная теннисная ракетка, вес 300 г",
        Price = 3700,
        ImageUrl = "https://cdn1.ozone.ru/s3/multimedia-1-v/7570730767.jpg",
        StockQuantity = 6
    },
    new Product 
    {
        Name = "Спортивный рюкзак Under Armour",
        Description = "Вместительный рюкзак с отделением для обуви, 30 л",
        Price = 4200,
        ImageUrl = "https://a.lmcdn.ru/product/U/N/UN001BUBVBL5_7001678_1_v1.jpg",
        StockQuantity = 10
    },
    new Product 
    {
        Name = "Скакалка с подсчетом оборотов",
        Description = "Скоростная скакалка со счетчиком прыжков",
        Price = 1500,
        ImageUrl = "https://avatars.mds.yandex.net/get-mpic/5138384/img_id8919825101642135218.jpeg/orig",
        StockQuantity = 25
    },
};
           context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}