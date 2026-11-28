using Microsoft.AspNetCore.Mvc;
using MVC01.Models;

namespace MVC01.Controllers
{
    [Route("Test")]
    public class ProductsController : Controller
    {
        #region Action And ActionResult
        public IActionResult Index()
        {
            return View();
        }
        #region Getb Products
        [HttpGet]
        public JsonResult GetProducts()
        {
            var products = new List<Product>()
  {
       new Product() { Id = 10, Name = "Laptop" },
       new() { Id = 20, Name = "Mobile" },
  };
            return Json(products);
        }

        #endregion

        #region GetProductsById
        [HttpGet]
        public IActionResult GetProductById(int Id)
        {
            if (Id < 0)
                return BadRequest();
            else if (Id == 0)
                return RedirectToAction(nameof(Index));
            else if (Id < 10)
                return NotFound();
            else
                return Json(new Product() { Id = Id, Name = "Laptop" });
        }
        #endregion

        [HttpGet]
        public IActionResult RedirectAction()
        {
            return Redirect("https://docs.google.com/presentation/d/1ZlvjWbt915O8pfymc-9NB4CHOKnzYYWJ/edit?usp=drive_web&ouid=113664278263197879357&rtpof=true");
        }

        [HttpGet]
        public IActionResult FileAction()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes("wwwroot/Files/1 DL.pdf");
            return File(fileBytes, "application/pdf", "sample.pdf");
        }
        #endregion

        #region Routing
        [HttpGet("json")]
        public IActionResult JsonAction()
        {
            return Json("Hello From Json  Ation");
        }

        [HttpGet("ProductCode/{Code:int}")]
        public IActionResult GetProductByCode(int Code)
        {
            return Json(new Product { Id = Code, Name = "Product01" });
        }
        #endregion

        #region Model Binding

        [HttpGet]
        public IActionResult Search(ProductsFilter filter)
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetById([FromQuery] int id, [FromQuery(Name = "id2")] int otherId)
        {
            return Json(new { source = "Query", id, otherId });
        }

        #endregion
    }
}
