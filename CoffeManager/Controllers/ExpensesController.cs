using CoffeManager.Data;
using CoffeManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoffeManager.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    public class ExpensesController : ControllerBase
    {
        private readonly CafeDbContext _context;

        public ExpensesController(CafeDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Expenses.ToList());
        }

        [HttpPost]
        public IActionResult Create(Expense expense)
        {
            expense.CreatedAt = DateTime.Now;
            _context.Expenses.Add(expense);
            _context.SaveChanges();

            return Ok(expense);
        }
    }
}
