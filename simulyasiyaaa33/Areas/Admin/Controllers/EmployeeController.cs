using Microsoft.AspNetCore.Mvc;
using simulyasiyaaa33.Services.Interfaces;

namespace simulyasiyaaa33.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeServices _employeeServices;
        public EmployeeController(IEmployeeServices employeeServices)
        {
            _employeeServices = employeeServices;
        }
        public async Task<IActionResult> Index()
        {
            var model = await _employeeServices.GetAllAdminAsync();
            return View(model);
        }
    }
}
