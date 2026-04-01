using StockManagement.Application.Interfaces;
using StockManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockManagement.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new List<Product>
        {
            new Product {Id=1 , Name ="Laptop", Quantity=2 , Price=1400 },
            new Product { Id = 2, Name = "Mouse", Quantity=5 , Price=400 },
            new Product { Id = 3, Name = "Keyboard", Quantity=2 , Price=800 }
        };

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAll()
        {
            return _products;
        }
        public Product? GetById(int id) 
        {
            NotImplementedException? notimpl = new NotImplementedException();
         throw notimpl ;
        }

        public Product Update(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
