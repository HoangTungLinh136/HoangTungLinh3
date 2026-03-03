using Bai3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai3.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
{

        new Product { Id = 1, Name = "Laptop", Price = 1500, Description = "Powerful laptop" },
        new Product { Id = 2, Name = "Mouse", Price = 25, Description = "Wireless mouse" },
        new Product { Id = 3, Name = "Keyboard", Price = 50, Description = "Mechanical keyboard" }
    };
        public IActionResult Index()
        {
            return View(products);
        }
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product product)
        {
            products.Add(product);
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        //[HttpPost]
        //public IActionResult Delete(Product product)
        //{
        //    var p=products.FirstOrDefault(x => x.Id==product.Id);
        //    products.Remove(p);
        //    return RedirectToAction(nameof(Index));
        //}
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                products.Remove(product);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}