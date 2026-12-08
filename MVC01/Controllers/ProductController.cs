using Microsoft.AspNetCore.Mvc;
using MVC01.Models;
using System.Net.Security;

namespace MVC01.Controllers
{
    public class ProductController : Controller
    {
        // Action
        //[HttpGet]  // By default, HttpGet
        //Get -> BaseUrl/Product/TestAction
        //public ContentResult Index() 
        //{
        //    //ContentResult result = new ContentResult() 
        //    //{
        //    //    Content = "<h1>Hello from Index</h1>",
        //    //    StatusCode = 1000,
        //    //    ContentType = "text/html"

        //    //};
        //    //return result;

        //    return Content("<h1>Hello from Index</h1>", "text/html");

        //}
        [HttpGet]
        public ViewResult Index() 
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetProducts() 
        {
            var products = new List<Product>()
            {
                new Product {Id = 10, Name = "PC"},
                new Product {Id = 20, Name = "Moblie"}
            };
            return Json(products);
        }

        public IActionResult GetProductById(int id) 
        {
            if (id < 0)
                return BadRequest();
            else if (id == 0)
                return RedirectToAction(nameof(Index));
            else if (id < 10)
                return NotFound();
            else
                return Json(new Product() { Id = id, Name = "Laptop" });

        }

        public IActionResult RedirectToLink()
        {
            return Redirect("https://routeeg.com/");
        }

        public IActionResult FileAction() 
        {
            var filebytes = System.IO.File.ReadAllBytes("wwwroot/Files/Assignment03 OOP  .docx.pdf");
            return File(filebytes, "Application/pdf", "test.pdf");
        }

    }
}
