using System;
using System.Net;
using System.Web.Http;
using AdoNetDataService.Models;
using AdoNetDataService.Repositories;
using AdoNetDataService.Services;

namespace AdoNetDataService.Controllers
{
    [RoutePrefix("api/products")]
    public class ProductsController : ApiController
    {
        private readonly ProductRepository _repository = new ProductRepository();

        // GET api/products (cached for CacheExpirationSeconds)
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            var products = ProductCache.GetOrCreate(
                ProductCache.AllProductsKeyValue, () => _repository.GetAll());
            return Ok(products);
        }

        // GET api/products/5
        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var product = _repository.GetById(id);
            return product == null ? (IHttpActionResult)NotFound() : Ok(product);
        }

        // GET api/products/disconnected
        [HttpGet, Route("disconnected")]
        public IHttpActionResult GetDisconnected()
        {
            var data = _repository.GetProductsDataSet();
            return Ok(data.Tables["Products"]);
        }

        // POST api/products
        [HttpPost, Route("")]
        public IHttpActionResult Create(Product product)
        {
            if (product == null) return BadRequest("Request body is required.");
            if (string.IsNullOrWhiteSpace(product.Name)) return BadRequest("Name is required.");
            if (product.Name.Length > 120) return BadRequest("Name must be 120 characters or fewer.");
            if (product.Price < 0 || product.Stock < 0) return BadRequest("Price and stock cannot be negative.");

            var id = _repository.Create(product);
            ProductCache.Invalidate();
            product.ProductId = id;
            return Content(HttpStatusCode.Created, product);
        }

        // PUT api/products/5
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, Product product)
        {
            if (product == null) return BadRequest("Request body is required.");
            if (string.IsNullOrWhiteSpace(product.Name)) return BadRequest("Name is required.");
            if (product.Name.Length > 120) return BadRequest("Name must be 120 characters or fewer.");
            if (product.Price < 0 || product.Stock < 0) return BadRequest("Price and stock cannot be negative.");

            if (!_repository.Update(id, product)) return NotFound();
            ProductCache.Invalidate();
            return Ok(new { message = "Product updated successfully." });
        }

        // DELETE api/products/5
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            if (!_repository.Delete(id)) return NotFound();
            ProductCache.Invalidate();
            return Ok(new { message = "Product deleted successfully." });
        }
    }
}
