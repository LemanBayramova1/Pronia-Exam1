using Microsoft.AspNetCore.Mvc;
using Pronia_Exam1.Models;

namespace Pronia_Exam1.ViewModels
{
    public class HomeVM
    {
        public List<Product> Products { get; set; }
        public List<Slider> Sliders { get; set; }
    }
}
