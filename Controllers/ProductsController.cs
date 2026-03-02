using JWT_Authentications.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Authentications.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private static List<Product> products = new List<Product>
    {
        new Product{ Id = 1, Name = "Laptop" },
        new Product{ Id = 2, Name = "Mobile" }
    };

        // 🔹 USER + ADMIN can see
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Get()
        {
            return Ok(products);
        }

        // 🔹 ADMIN only
        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Add(Product product)
        {
            products.Add(product);
            return Ok("Product Added");
        }

        // 🔹 ADMIN only
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, Product product)
        {
            var existing = products.FirstOrDefault(x => x.Id == id);
            if (existing == null) return NotFound();

            existing.Name = product.Name;
            return Ok("Product Updated");
        }

        // 🔹 ADMIN only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(x => x.Id == id);
            if (product == null) return NotFound();

            products.Remove(product);
            return Ok("Product Deleted");
        }


    }
}
