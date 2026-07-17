using EmployeeManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();

            ViewBag.TotalEmployees = employees.Count;

            ViewBag.ActiveEmployees =
                employees.Count(e => e.IsActive);

            ViewBag.InactiveEmployees =
                employees.Count(e => !e.IsActive);

            ViewBag.Departments =
                employees.Select(e => e.Department)
                         .Distinct()
                         .Count();

            return View(employees);
        }
    }
}