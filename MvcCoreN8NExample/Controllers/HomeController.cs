using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcCoreN8NExample.Models;
using MvcCoreN8NExample.Servicios;

namespace MvcCoreN8NExample.Controllers
{
    public class HomeController : Controller
    {
        private N8NService service;
        public HomeController(N8NService service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.atleticodemadrid.com/");
            urlList.Add("https://deportivoalaves.com/es/");
            ViewData["URLS"] = urlList;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(string web)
        {
            Response response = await this.service.Execute(web);
            List<string> urlList = new List<string>();
            urlList.Add("https://www.atleticodemadrid.com/");
            urlList.Add("https://deportivoalaves.com/es/");
            ViewData["URLS"] = urlList;
            return View(response.Imagenes);
        }
        public IActionResult Privacy()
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
