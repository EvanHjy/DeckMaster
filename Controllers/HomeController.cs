using Microsoft.AspNetCore.Mvc;

namespace DeckMaster.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _config;
        public HomeController(ILogger<HomeController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }

        public IActionResult Index()
        {
            var key = _config["Recaptcha:SiteKey"];
            Console.WriteLine($"SiteKey: {key}");

            return View();
        }

    }
}
