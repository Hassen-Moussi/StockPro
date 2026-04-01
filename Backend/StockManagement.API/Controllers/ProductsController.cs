using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockManagement.Application.Interfaces;

namespace StockManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController (IProductRepository repository)
        {
            _productRepository = repository;
        }


        [HttpGet]   
        public ActionResult GetAll()
        {
            var products = _productRepository.GetAll();
            return Ok(products);
        }
    }
}
