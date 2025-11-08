using System.Runtime.InteropServices;
using ProductsAPI.Models;

namespace ProductsAPI.Repository
{
    public interface IProductRepository
    {
        List<Product> Getallproducts();

       void AddProduct(Product product);

        bool Deleteproduct(int id);
    }
}
