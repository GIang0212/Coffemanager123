using CoffeManager.Data;
using CoffeManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeManager.Controllers
{
    [ApiController]
    [Route("api/tables")]
    public class TablesController : ControllerBase
    {
        private readonly CafeDbContext _context;

        public TablesController(CafeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.CafeTables.ToList());
        }

        [HttpPost]
        public IActionResult Create(CafeTable table)
        {
            _context.CafeTables.Add(table);
            _context.SaveChanges();
            return Ok(table);
        }

        [HttpPut("{id}/status")]
        public IActionResult UpdateStatus(int id, string status)
        {
            var table = _context.CafeTables.Find(id);
            if (table == null) return NotFound();

            table.Status = status;
            _context.SaveChanges();

            return Ok(table);
        }
    }
}
