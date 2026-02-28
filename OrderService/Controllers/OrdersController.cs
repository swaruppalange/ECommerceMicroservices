using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using System.Net.Http;
using System.Text.Json;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public OrdersController(AppDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Orders.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            var client = _httpClientFactory.CreateClient();

            // Call ProductService
            var response = await client.GetAsync("https://localhost:44308/api/Products");

            if (!response.IsSuccessStatusCode)
                return BadRequest("ProductService not reachable");

            var content = await response.Content.ReadAsStringAsync();

            if (!content.Contains(order.ProductName ?? ""))
                return BadRequest("Product does not exist");

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(order);
        }
    }
}