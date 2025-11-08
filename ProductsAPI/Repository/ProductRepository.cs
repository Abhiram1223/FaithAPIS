using ProductsAPI.Models;

namespace ProductsAPI.Repository
{
    public class ProductRepository : IProductRepository
    {
        List<Product> products;
        public ProductRepository()
        {
            products = new List<Product>();

            products.Add(new Product { Id = 1, Name = "Iphone17 pro", Price = 140000 });
            products.Add(new Product { Id = 1, Name = "Tablet", Price = 90000 });
            products.Add(new Product { Id = 1, Name = "TV", Price = 139000 });
        }

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public bool Deleteproduct(int id)
        {
            Product existingproduct = products.Find(x => x.Id == id);
            if (existingproduct != null)
            {
                products.Remove(existingproduct);
                return true;
            }
            else
            {
                return false;

            }
        }

        

        public List<Product> Getallproducts()
        {
            return products;
        }

    }
}
