using Microsoft.AspNetCore.Mvc;
using SistemaAnimaisMVC.Models;
using System.Collections.Generic;

namespace SistemaAnimaisMVC.Controllers
{
    public class AnimaisController : Controller
    {
        public IActionResult Index()
        {
            // Lista simulada (sem banco de dados)
            List<Animal> animais = new List<Animal>
            {
                new Leao("Simba"),
                new Elefante("Dumbo")
            };

            return View(animais);
        }
    }
}
