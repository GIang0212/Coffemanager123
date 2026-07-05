using CoffeManager.Data;
using CoffeManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeManager.Controllers
{
    [ApiController]
    [Route("api/menu")]
    public class MenuController : ControllerBase
    {
        private readonly CafeDbContext _context;

        public MenuController(CafeDbContext context)
        {
            _context = context;
        }

        [HttpGet("{branchId}")]
        public IActionResult GetByBranch(int branchId)
        {
            return Ok(_context.MenuItems.Where(x => x.BranchId == branchId));
        }

        [HttpPost]
        public IActionResult Create(MenuItem item)
        {
            _context.MenuItems.Add(item);
            _context.SaveChanges();
            return Ok(item);
        }
    }
}
