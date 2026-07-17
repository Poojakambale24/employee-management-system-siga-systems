using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var attendanceList =
                _context.Attendances.ToList();

            return View(attendanceList);
        }
        // ========================
        // CREATE GET
        // ========================

        public IActionResult Create()
        {
            ViewBag.EmployeeList = _context.Employees.ToList();

            return View();
        }

        // ========================
        // CREATE POST
        // ========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Attendance attendance)
        {
            if (ModelState.IsValid)
            {
                _context.Attendances.Add(attendance);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(attendance);
        }
    }
}