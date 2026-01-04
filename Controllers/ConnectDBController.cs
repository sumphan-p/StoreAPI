using Microsoft.AspNetCore.Mvc;
using StoreAPI.Data;
namespace StoreAPI.Controllers;
// [Authorize]
[ApiController]
[Route("api/[controller]")]
public class ConnectDBController(ApplicationDbContext context) : ControllerBase
{
    private readonly ApplicationDbContext _context = context;
    // [AllowAnonymous]
    [HttpGet("test_db")]
    public void TestConnection()
    { if (_context.Database.CanConnect()) { Response.WriteAsync("Database Connected"); } else { Response.WriteAsync("Database Not Connected"); } }

}
