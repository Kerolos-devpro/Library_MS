using Library_MS.Data_Access;
using Library_MS.Models;
using Library_MS.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library_MS.Controllers
{
    [Authorize(Roles = SD.adminRole)]
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext applicationDb;

        public CategoryController(ApplicationDbContext applicationDb)
        {
            this.applicationDb = applicationDb;
        }
        public IActionResult Index()
        {
            var Categories = applicationDb.Categories.ToList();
            return View(Categories);
        }
        [HttpGet]
        public IActionResult Create()
        {
            Category category = new Category();
            return View(category);
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                applicationDb.Categories.Add(category);
                applicationDb.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }
        [HttpGet]
        public IActionResult Edit(int Id)
        {
            var Category = applicationDb.Categories.Where(c => c.Id == Id).FirstOrDefault();
            return View(Category);
        }
        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                applicationDb.Update(category);
                applicationDb.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(category);
        }

        public IActionResult Delete(int Id)
        {
            Category category = new Category() { Id = Id };
            applicationDb.Categories.Remove(category);
            applicationDb.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

