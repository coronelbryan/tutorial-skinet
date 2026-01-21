using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetProductsAsync(string? brand, string? type, string? sort);
        Task<Product?> GetProductByIdAsync(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);
        bool Exists(int id);
        Task<bool> SaveAllAsync();
        Task<IReadOnlyCollection<string>> GetProductBrandsAsync();
        Task<IReadOnlyCollection<string>> GetProductTypesAsync();
    }
}