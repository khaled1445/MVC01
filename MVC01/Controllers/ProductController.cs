using Microsoft.AspNetCore.Mvc;
using MVC01.Models;
using System.Net.Security;

namespace MVC01.Controllers
{
    //[Route("test")]
    public class ProductController : Controller
    {
        // Get BaseUrl/Products/GetById  -> id=0 , otherId=0
        // Get BaseUrl/Products/GetById/10  -> id=0 , otherId=0 [only get from query]
        // Get BaseUrl/Products/GetById?id10  -> id=10 , otherId=0 
        // Get BaseUrl/Products/GetById?otherId=10  -> id=0 , otherId=0 [only get with name id2] 
        // Get BaseUrl/Products/GetById?id2=10  -> id=0 , otherId=10   
        [HttpGet]
        public IActionResult GetById([FromQuery] int id,[FromQuery(Name = "id2")] int otherId)
        {
            return View();
        }

        [HttpGet]
        public IActionResult Search(ProductFilter filter) // Binder create new object From Product Filter, FIll each Property By It's name  
        {
            return View();
        }



        // Get BaseUrl/Product/SearchById => Id = 0
        // Get BaseUrl/Product/SearchById/10 => Id = 10 [Bind From Route]
        // Get BaseUrl/Product/SearchById?id=10 => Id = 10 [Bind From Query]
        // Get BaseUrl/Product/SearchById/10?id=10 => Id = 10 [By Order Bind From Route]

        [HttpGet]
        public IActionResult SearchById(int id) 
        {
            return View();
        }




        //Get BaseUrl/json
        [HttpGet("json")]
        public IActionResult JsonAction() 
        {
            return Json("Hello From Json Action");
        }

        [HttpGet("ProductCode/{code:int}")]
        public IActionResult GetProductByCode(int code) 
        {
            return Json(new Product() { Id = code, Name = "airpods" });
        }
        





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


        // BaseUrl/Products/GetProductsById/11
        // BaseUrl/Shop/11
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
