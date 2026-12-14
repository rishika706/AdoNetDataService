using System;
using System.Web.Http;
using AdoNetDataService.Models;
using AdoNetDataService.Repositories;
using AdoNetDataService.Services;

namespace AdoNetDataService.Controllers
{
    [RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        private readonly ProductRepository _repository = new ProductRepository();

        // POST api/orders : inserts an order and updates product stock in one transaction.
        [HttpPost, Route("")]
        public IHttpActionResult Create(OrderRequest request)
        {
            if (request == null) return BadRequest("Request body is required.");
            if (request.ProductId <= 0 || request.Quantity <= 0)
                return BadRequest("ProductId and Quantity must be greater than zero.");

            try
            {
                int orderId = _repository.CreateOrder(request.ProductId, request.Quantity);
                ProductCache.Invalidate();
                return Ok(new { orderId = orderId, message = "Order created and stock updated." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
