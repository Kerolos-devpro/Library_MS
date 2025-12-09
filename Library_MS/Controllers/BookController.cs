using Library_MS.Data_Access;
using Library_MS.Models;
using Library_MS.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Library_MS.Controllers
{
    [Authorize(Roles = SD.adminRole)]
  
    public class BookController : Controller
    {
        private readonly ApplicationDbContext applicationDb;

        public BookController(ApplicationDbContext applicationDb)
        {
            this.applicationDb = applicationDb;
        }
        public IActionResult Index()
        {
            var books = applicationDb.Books.ToList();
            return View(books);
        }
        public IActionResult Details(int Id) { 
          var book = applicationDb.Books. Include(book => book.Category).Where(book => book.Id == Id).FirstOrDefault();
          return View(book);
        }
        public IActionResult Create() {
            var categories = applicationDb.Categories.
               Select(e => new SelectListItem { Text = e.Name, Value = e.Id.ToString() }).ToList();
            ViewBag.Categories = categories;
            Book book = new Book();
          return View(book);
        }
        [HttpPost]
        public IActionResult Create(Book book, IFormFile ImageUrl) {
            if (ModelState.IsValid)
            {
                if (ImageUrl.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageUrl.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        ImageUrl.CopyTo(stream);
                    }
                    book.ImageUrl = fileName;
                }
                applicationDb.Books.Add(book);
                applicationDb.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult Edit(int Id)
        {
            var product = applicationDb.Books.Where(c => c.Id == Id).FirstOrDefault();
            var categories = applicationDb.Categories.
                Select(e => new SelectListItem { Text = e.Name, Value = e.Id.ToString() }).ToList();
            ViewBag.Categories = categories;
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Book book, IFormFile ImageUrl)
        {
            ModelState.Remove("ImageUrl");
            var oldBook = applicationDb.Books.AsNoTracking().Where(c => c.Id == book.Id).FirstOrDefault();
            
            if (ModelState.IsValid)
            {
                if (ImageUrl != null && ImageUrl.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageUrl.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", fileName);
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", oldBook.ImageUrl);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        ImageUrl.CopyTo(stream);
                    }

                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }

                    book.ImageUrl = fileName;
                }
                else
                {
                    book.ImageUrl = oldBook.ImageUrl;
                }
                applicationDb.Update(book);
                applicationDb.SaveChanges();
                TempData["successMessage"] = "Product updated successfully!";
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult Delete(int Id)
        {
            Book book = new Book { Id = Id };
            applicationDb.Books.Remove(book);
            applicationDb.SaveChanges();
            TempData["successMessage"] = "Product deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
