using Microsoft.AspNetCore.Mvc;
using OrderDockerApi.Models;

namespace OrderDockerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> Orders = new();
        private readonly HttpClient _httpClient;

        public OrdersController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ProductService");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            
            var response = await _httpClient.GetAsync($"api/products/{order.ProductId}");
            if (!response.IsSuccessStatusCode)
                return NotFound($"Product with ID {order.ProductId} not found in ProductService.");

            var product = await response.Content.ReadFromJsonAsync<Product>();


            order.Id = Orders.Any() ? Orders.Max(o => o.Id) + 1 : 1;
            order.TotalPrice = (product?.Price ?? 0) * order.Quantity;

            Orders.Add(order);
            return CreatedAtAction(nameof(GetAll), order);
        }
    }
}
