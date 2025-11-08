using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Models;
using ProductsAPI.Repository;

namespace ProductsAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        IProductRepository productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            //ProductRepository productsRepository = new ProductRepository();
            return Ok(productRepository.Getallproducts());
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            productRepository.AddProduct(product);
            return Ok("Product Successfully added");
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            bool isDeleted = productRepository.Deleteproduct(id);
            if (isDeleted)
            {
                return Ok("Product with id:" + id + "Removed sucessfully");

            }
            else
            {
                return Ok("Product doesnt exist try adding first!.");
            }
        }
    }
}
