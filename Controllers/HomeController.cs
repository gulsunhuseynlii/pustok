using Microsoft.AspNetCore.Mvc;
using Pustok.DAL;
using Pustok.Models;

namespace Pustok.Controllers
{
    public class HomeController : Controller
    {
        public readonly AppDBContext _context;
        public HomeController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> Products = new List<Product>
            {
                new Product
                {
                    Name = "Phone",
                    Brand = "Iphone",
                    Price = 2000,
                    DiscountPrice = 150,
                    ImageUrl = "product-1.jpg"
                },
                new Product
                {
                    Name = "TV",
                    Brand = "Olg",
                    Price = 2500,
                    DiscountPrice = 200,
                    ImageUrl = "product-2.jpg"
                },
                new Product
                {
                    Name = "Laptop",
                    Brand = "MacBook",
                    Price = 4000,
                    DiscountPrice = 250,
                    ImageUrl = "product-3.jpg"
                },


            };

            _context.AddRange(Products);
            _context.SaveChanges();

            return View(_context.Products.ToList());
        }
    }
}
