using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pronia_Exam1.DAL;
using Pronia_Exam1.Models;
using Pronia_Exam1.ViewModels;
using System.Collections.Generic;

namespace Pronia_Exam1.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // var products = new List<Product>
            // {
            //     new Product { Id = 1, Title = "Zamioculcas Zamiifolia", ImageUrl = "1-5-270x300.jpg", Price = 28.50m },
            //     new Product { Id = 2, Title = "Calathea Orbifolia", ImageUrl = "1-5-270x300.jpg", Price = 32.00m },
            //     new Product { Id = 3, Title = "Boston Fern", ImageUrl = "1-10-270x300.jpg", Price = 19.25m },
            //     new Product { Id = 4, Title = "Bird of Paradise", ImageUrl = "1-2-270x300.jpg", Price = 75.00m },
            //     new Product { Id = 5, Title = "Pothos", ImageUrl = "1-5-270x300.jpg", Price = 14.50m },
            //     new Product { Id = 6, Title = "English Ivy", ImageUrl = "1-10-270x300.jpg", Price = 16.80m },
            //     new Product { Id = 7, Title = "Orchid", ImageUrl = "1-5-270x300.jpg", Price = 42.00m },
            //     new Product { Id = 8, Title = "Dragon Tree", ImageUrl = "1-5-270x300.jpg", Price = 38.90m }
            // };


            // List<Slider> sliders = new List<Slider>
            // { new Slider { Id = 1, Discount = 20, Title = "Ağıllı", Desc = "Tələbələr", ImageUrl = "1-1-570x633.jpg" },
            //new Slider { Id = 2, Discount = 15, Title = "Yaz Fürsəti", Desc = "Bütün bitkilərə endirim", ImageUrl = "1-3-570x633.jpg" },
            //new Slider { Id = 3, Discount = 10, Title = "Yeni Kolleksiya", Desc = "Evinizi yaşıllaşdırın", ImageUrl = "1-1-570x633.jpg" },

            // };

            // _context.Products.AddRange(products);
            // _context.Sliders.AddRange(sliders);
            // _context.SaveChanges();


            List<Slider> sliders = _context.Sliders.ToList();
            List<Product> products = _context.Products
                .Include(p => p.Images)
                .ToList();



            HomeVM homeVm = new HomeVM
            {
                Products = products,
                Sliders = sliders
            };

            return View(homeVm);
        }


            public IActionResult Details(int id)
        {
                 Product singleProduct = _context.Products
         .Include(p => p.Reviews)
         .Include(p => p.Categories)
         .Include(p => p.Tags)
         .Include(p => p.Images) // <-- Bu sətir varmı?
         .FirstOrDefault(p => p.Id == id);
            return View(singleProduct);
        }
    }
}