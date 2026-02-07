using Microsoft.AspNetCore.Mvc;
using CollegeWebApplication1.Data;

namespace CollegeWebApplication1.Controllers
{
    public class StudentController : Controller
    {
        private readonly CollegeDBContext _context;
        public StudentController(CollegeDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
