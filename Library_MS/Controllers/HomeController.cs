using Library_MS.Data_Access;
using Library_MS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Library_MS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public HomeController(ILogger<HomeController> logger , ApplicationDbContext dbContext , UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public IActionResult Index()
        {
            if (!User.Identity.IsAuthenticated)
            {
               
                return Redirect("/Identity/Account/Login");
            }
            var books = dbContext.Books.Include(book => book.Category).ToList();
            return View(books);
        }
        public IActionResult Details(int Id)
        {
            if (!User.Identity.IsAuthenticated)
            {
               
                return Redirect("/Identity/Account/Login");
            }
            var book = dbContext.Books.Include(book => book.Category).Where(book => book.Id == Id).FirstOrDefault();
            return View(book);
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
