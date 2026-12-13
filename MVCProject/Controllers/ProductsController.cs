using MVCProject.Models;
using Microsoft.AspNetCore.Mvc;
using MVCProject.ViewModels;

namespace MVCProject.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 25000
            },
            new Product
            {
                Id = 2,
                Name = "Mouse",
                Price = 500
            },
            new Product
            {
                Id = 3,
                Name = "Keyboard",
                Price = 1200
            },
            new Product
            {
                Id = 4,
                Name = "Monitor",
                Price = 7000
            }
        };

        //[nonaction]
        //[httpget("index")]
        //public IActionResult Index()
        //{
        //    //viewbag.title = "all products";

        //    //return View(products);
        //}

        public IActionResult Index()
        {
            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var product = new Product
            {
                Id = products.Count + 1,
                Name = model.Name,
                Price = model.Price,
                Description = model.Description,
                StockQuantity = model.StockQuantity
            };

            products.Add(product);

            TempData["SuccessMessage"] = "Product created successfully!";

            return RedirectToAction("Index");
        }

        //[HttpGet]
        //public IActionResult GetProducts()
        //{
        //    return Json(products);
        //}

        //public IActionResult Details(int id)
        //{
        //    //return Content($"ID: {id}");

        //    //ViewData["Title"] = "Products Page";
        //    //ViewData["Message"] = "Welcome to Products";
        //    //return View();
        //    //ViewBag.Title = "Products Page";
        //    //ViewBag.Count = 10;

        //    var p = products.FirstOrDefault(p => p.Id == id);
        //    if (p == null) { return NotFound(); }

        //    return View(p);
        //}

        //public IActionResult Search(string name)
        //{


        //    if (string.IsNullOrWhiteSpace(name))
        //    {
        //        return Json(new List<Product>());
        //    }

        //    var result = products
        //            .Where(p => p.Name.Contains(name ?? "", StringComparison.OrdinalIgnoreCase))
        //            .ToList();

        //    if (!result.Any()) { return NotFound("Products not found"); }

        //    return Json(result);
        //}

        //[HttpGet]
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //[HttpPost]
        ////[ValidateAntiForgeryToken]
        //public IActionResult Create(Product product)
        //{
        //    products.Add(product);
        //    return RedirectToAction("Index");
        //}

        //public IActionResult Delete(int id)
        //{
        //    var p = products.FirstOrDefault(p => p.Id == id);
        //    if (p == null) { return NotFound(); }
        //    products.Remove(p);
        //    return RedirectToAction("Index");
        //}

        //public IActionResult Welcome()
        //{
        //    TempData["Message"] = "Welcome to our store";

        //    return RedirectToAction("Index");
        //}

        //public IActionResult GetProduct(int id)
        //{
        //    Product p1 = new Product
        //    {
        //        Id = id,
        //        Name = "Laptop",
        //        Price = 10000,
        //        Description = "Work shop laptop"
        //    };

        //    return Json(p1);
        //}

        //public IActionResult NotHere()
        //{
        //    return BadRequest("Welcome");
        //}

        //public IActionResult Create()
        //{
        //    TempData["Success"] = "Product Created Successfully";

        //    return RedirectToAction("Index");
        //}
    }
}