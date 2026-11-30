using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP2GESTIONDESARTICLES.Models;

namespace TP2GESTIONDESARTICLES.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Action pour gérer l'affichage de la page d'accès refusé (403)
        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}