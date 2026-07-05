using CoffeManager.Data;
using CoffeManager.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/branches")]
public class BranchController : ControllerBase
{
    private readonly CafeDbContext _context;

    public BranchController(CafeDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_context.Branches.ToList());
    }

    [HttpPost]
    public IActionResult Create(Branch branch)
    {
        _context.Branches.Add(branch);
        _context.SaveChanges();
        return Ok(branch);
    }
}