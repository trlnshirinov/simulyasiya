using Microsoft.AspNetCore.Mvc;
using simulyasiyaaa33.Data;
using simulyasiyaaa33.Services.Interfaces;

namespace simulyasiyaaa33.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IEmployeeServices _empService;
        public HomeController(AppDbContext context, IEmployeeServices empService)
        {
            _context = context;
            _empService = empService;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _empService.GetAllAsync();
            return View(model);
        }
    }
}
