using companywebsite.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;



namespace companywebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Team()
        {
            return View();
        }

        public IActionResult Contact()
        {
            HomeViewModel model = new HomeViewModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Contact(HomeViewModel model)
        {
            string fname = model.FullName;
            string email = model.EmailAddress;
            string subject = model.Subject;
            string message = model.Message;
            return View("Success", model);
        }

        public IActionResult Success(HomeViewModel model)
        {
            return View(model);
        }

        public IActionResult Blog()
        {
            return View();
        }

        public IActionResult Pricing()
        {
            return View();
        }

        public IActionResult Testimonials()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Portfolio()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult ServiceDetails()
        {
            return View();
        }

        public IActionResult PortfolioDetails()
        {
            return View();
        }

        public IActionResult BlogDetails()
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
