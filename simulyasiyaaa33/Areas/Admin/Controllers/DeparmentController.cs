using Microsoft.AspNetCore.Mvc;
using simulyasiyaaa33.Services.Interfaces;

namespace simulyasiyaaa33.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DeparmentController : Controller
    {
        private readonly IDepartmentServices _dprService;
        public DeparmentController(IDepartmentServices dprService)
        {
            _dprService = dprService;
            
        }
        public async Task<IActionResult> Index()
        {
            var model = await _dprService.GetAllAdminAsync();
            return View(model);
        }
    }
}
