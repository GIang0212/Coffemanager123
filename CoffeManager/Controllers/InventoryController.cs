using CoffeManager.Data;
using CoffeManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeManager.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly CafeDbContext _context;

        public InventoryController(CafeDbContext context)
        {
            _context = context;
        }

        [HttpPost("transaction")]
        public IActionResult AddTransaction(InventoryTransaction tx)
        {
            var item = _context.Inventories.Find(tx.InventoryId);
            if (item == null) return NotFound();

            if (tx.Type == "IN")
                item.Quantity += tx.Quantity;
            else if (tx.Type == "OUT")
                item.Quantity -= tx.Quantity;

            _context.InventoryTransactions.Add(tx);
            _context.SaveChanges();

            return Ok(item);
        }
    }
}
