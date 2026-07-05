using CoffeManager.Data;
using CoffeManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeManager.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly CafeDbContext _context;

        public OrdersController(CafeDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateOrder(Order order)
        {
            order.Status = "Open";
            order.CreatedAt = DateTime.Now;

            _context.Orders.Add(order);

            var table = _context.CafeTables.Find(order.TableId);
            if (table != null)
                table.Status = "Occupied";

            _context.SaveChanges();

            return Ok(order);
        }
        [HttpPost("{orderId}/items")]
        public IActionResult AddItem(int orderId, OrderItem item)
        {
            var order = _context.Orders.Find(orderId);
            if (order == null) return NotFound();

            item.OrderId = orderId;
            _context.OrderItems.Add(item);

            order.TotalAmount += item.Price * item.Quantity;

            _context.SaveChanges();

            return Ok(order);
        }
        [HttpPost("{orderId}/pay")]
        public IActionResult Pay(int orderId, string method)
        {
            var order = _context.Orders.Find(orderId);
            if (order == null) return NotFound();

            order.Status = "Paid";

            var invoice = new Invoice
            {
                OrderId = orderId,
                Total = order.TotalAmount,
                PaymentMethod = method,
                PaidAt = DateTime.Now
            };

            _context.Invoices.Add(invoice);

            var table = _context.CafeTables.Find(order.TableId);
            if (table != null)
                table.Status = "Empty";

            _context.SaveChanges();

            return Ok(invoice);
        }
    }
}
