using System.Collections.Generic;
using System.Linq;
using EShop.Data.Models;
using EShop.DTOs;

namespace EShop.Services
{
    public class ProductService
    {
        private readonly List<Product> products = new();

        // CREATE
        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        // READ (всички продукти като DTO)
        public List<ProductDto> GetAllProducts()
        {
            return products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity
                })
                .ToList();
        }

        // READ по ID
        public ProductDto? GetProductById(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return null;
            return new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity
            };
        }

        // UPDATE (само цена и количество за пример)
        public bool UpdateProduct(int id, decimal newPrice, int newQuantity)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return false;
            p.Price = newPrice;
            p.Quantity = newQuantity;
            return true;
        }

        // DELETE
        public bool DeleteProduct(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return false;
            products.Remove(p);
            return true;
        }
    }
}
